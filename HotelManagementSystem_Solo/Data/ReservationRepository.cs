using System;
using System.Collections.Generic;
using System.Globalization;
using HotelManagementSystem_Solo.Models;
using Microsoft.Data.Sqlite;

namespace HotelManagementSystem_Solo.Data
{
    /// <summary>
    /// Reads and writes rows in the Reservations table, joined with Users and Rooms.
    /// This class only runs SQL. It does not check permissions, validate dates or
    /// decide whether an action is allowed; that all belongs to ReservationService.
    /// </summary>
    public static class ReservationRepository
    {
        // Format used to store and read the CreatedDate column.
        private const string CreatedDateFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// The columns a ReservationDetails row is built from: the reservation
        /// plus the guest it belongs to and the room it is for.
        /// </summary>
        private const string DetailsColumns = @"
            SELECT r.ReservationId, r.GuestId, u.GuestName, u.Email, u.Phone,
                   r.RoomId, rm.RoomNumber, rm.RoomType,
                   r.CheckInDate, r.CheckOutDate, r.Status, r.TotalPrice,
                   r.Notes, r.CreatedDate
            FROM Reservations r
            JOIN Users u ON u.UserId = r.GuestId
            JOIN Rooms rm ON rm.RoomId = r.RoomId";

        /// <summary>
        /// The only search fields that are allowed. Each one maps the text in the
        /// "Search by" box to a fixed piece of SQL, so a field name can never be
        /// pasted into the query. The value being searched for is always a parameter.
        /// </summary>
        private static readonly Dictionary<string, string> SearchFields = new()
        {
            { "Reservation ID", "r.ReservationId = $text" },
            { "Guest name", "u.GuestName LIKE $text ESCAPE '\\'" },
            { "Email address", "u.Email LIKE $text ESCAPE '\\'" },
            { "Phone number", "u.Phone LIKE $text ESCAPE '\\'" },
            { "Room number", "rm.RoomNumber = $text" },
            { "Check-in date", "r.CheckInDate = $text" }
        };

        /// <summary>
        /// Finds one reservation with its guest and room details.
        /// Returns null when there is no such reservation.
        /// </summary>
        public static ReservationDetails? GetDetailsById(int reservationId)
        {
            using SqliteConnection connection = Database.OpenConnection();
            return GetDetailsById(connection, null, reservationId);
        }

        /// <summary>
        /// Finds one reservation using a connection and transaction the caller already has
        /// open, so a status change can re-read the reservation after taking the write lock.
        /// </summary>
        public static ReservationDetails? GetDetailsById(SqliteConnection connection, SqliteTransaction? transaction, int reservationId)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = DetailsColumns + @"
                WHERE r.ReservationId = $reservationId
                LIMIT 1;";
            command.Parameters.AddWithValue("$reservationId", reservationId);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadDetails(reader) : null;
        }

        /// <summary>
        /// Returns one guest's reservations, newest first.
        /// </summary>
        public static List<ReservationDetails> GetDetailsForGuest(int guestId)
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = DetailsColumns + @"
                WHERE r.GuestId = $guestId
                ORDER BY r.ReservationId DESC;";
            command.Parameters.AddWithValue("$guestId", guestId);

            return ReadAll(command);
        }

        /// <summary>
        /// Returns every reservation with its guest and room details, newest first.
        /// </summary>
        public static List<ReservationDetails> GetAllDetails()
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = DetailsColumns + @"
                ORDER BY r.ReservationId DESC;";

            return ReadAll(command);
        }

        /// <summary>
        /// Searches reservations by one chosen field. The field must be one of the
        /// whitelisted "Search by" choices; anything else returns an empty list.
        /// </summary>
        public static List<ReservationDetails> Search(string field, string text)
        {
            if (!SearchFields.TryGetValue(field, out string? condition))
            {
                return new List<ReservationDetails>();
            }

            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = DetailsColumns + @"
                WHERE " + condition + @"
                ORDER BY r.ReservationId DESC;";

            // Guest name, email and phone are "contains" matches; the rest are exact.
            if (field == "Guest name" || field == "Email address" || field == "Phone number")
            {
                // Escape the LIKE wildcards so "%" or "_" typed by the user are matched literally.
                string escaped = text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
                command.Parameters.AddWithValue("$text", $"%{escaped}%");
            }
            else if (field == "Reservation ID")
            {
                if (!int.TryParse(text, out int reservationId))
                {
                    return new List<ReservationDetails>();
                }

                command.Parameters.AddWithValue("$text", reservationId);
            }
            else if (field == "Check-in date")
            {
                if (!DateTime.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime checkIn))
                {
                    return new List<ReservationDetails>();
                }

                command.Parameters.AddWithValue("$text", Database.ToDateText(checkIn));
            }
            else
            {
                command.Parameters.AddWithValue("$text", text.Trim());
            }

            return ReadAll(command);
        }

        /// <summary>
        /// SQL condition that is true when reservation alias "a" blocks its room for the stay
        /// $checkIn to $checkOut. Two stays overlap when each starts before the other ends, so
        /// back-to-back stays (check-out = next check-in) do not block each other.
        /// Reserved and Checked In stays block the room. A Checked In guest who is still in the
        /// room after their check-out date keeps blocking it until they are checked out
        /// (their stay is treated as lasting until at least tomorrow), so nobody can be booked
        /// into a room while somebody is in it.
        /// Use AddBlockingParameters to supply the parameters.
        /// </summary>
        public static string BlockingCondition(string a)
        {
            return $@"{a}.Status IN ($reserved, $checkedIn)
                  AND {a}.CheckInDate < $checkOut
                  AND (CASE WHEN {a}.Status = $checkedIn AND {a}.CheckOutDate < $tomorrow
                            THEN $tomorrow ELSE {a}.CheckOutDate END) > $checkIn";
        }

        /// <summary>
        /// Adds the parameters used by BlockingCondition.
        /// </summary>
        public static void AddBlockingParameters(SqliteCommand command, DateTime checkIn, DateTime checkOut)
        {
            command.Parameters.AddWithValue("$reserved", ReservationStatuses.Reserved);
            command.Parameters.AddWithValue("$checkedIn", ReservationStatuses.CheckedIn);
            command.Parameters.AddWithValue("$checkIn", Database.ToDateText(checkIn));
            command.Parameters.AddWithValue("$checkOut", Database.ToDateText(checkOut));
            command.Parameters.AddWithValue("$tomorrow", Database.ToDateText(DateTime.Today.AddDays(1)));
        }

        /// <summary>
        /// Counts the active reservations on a room that overlap the given dates.
        /// Pass excludeId to ignore the reservation being edited; pass null when creating.
        /// </summary>
        public static bool HasOverlap(int roomId, DateTime checkIn, DateTime checkOut, int? excludeId)
        {
            using SqliteConnection connection = Database.OpenConnection();
            return HasOverlap(connection, null, roomId, checkIn, checkOut, excludeId);
        }

        /// <summary>
        /// Counts the overlapping active reservations using a connection and transaction the
        /// caller already has open, so the check and the following write stay in one
        /// transaction and two users cannot book the same room at once.
        /// </summary>
        public static bool HasOverlap(SqliteConnection connection, SqliteTransaction? transaction, int roomId, DateTime checkIn, DateTime checkOut, int? excludeId)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COUNT(1)
                FROM Reservations x
                WHERE x.RoomId = $roomId
                  AND " + BlockingCondition("x") + @"
                  AND ($excludeId IS NULL OR x.ReservationId <> $excludeId);";

            command.Parameters.AddWithValue("$roomId", roomId);
            AddBlockingParameters(command, checkIn, checkOut);
            command.Parameters.AddWithValue("$excludeId", excludeId.HasValue ? excludeId.Value : DBNull.Value);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            long count = Convert.ToInt64(command.ExecuteScalar());
            return count > 0;
        }

        /// <summary>
        /// True when another reservation for the room is Checked In, meaning a guest is in the
        /// room right now. Used before checking a new guest in.
        /// </summary>
        public static bool HasOtherGuestCheckedIn(SqliteConnection connection, SqliteTransaction? transaction, int roomId, int reservationId)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COUNT(1)
                FROM Reservations
                WHERE RoomId = $roomId
                  AND Status = $checkedIn
                  AND ReservationId <> $reservationId;";
            command.Parameters.AddWithValue("$roomId", roomId);
            command.Parameters.AddWithValue("$checkedIn", ReservationStatuses.CheckedIn);
            command.Parameters.AddWithValue("$reservationId", reservationId);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            return Convert.ToInt64(command.ExecuteScalar()) > 0;
        }

        /// <summary>
        /// Adds a reservation and returns its new id.
        /// </summary>
        public static int Insert(int guestId, int roomId, DateTime checkIn, DateTime checkOut, string status, decimal totalPrice, string? notes)
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

            int reservationId = Insert(connection, transaction, guestId, roomId, checkIn, checkOut, status, totalPrice, notes);
            transaction.Commit();
            return reservationId;
        }

        /// <summary>
        /// Adds a reservation using a connection and transaction the caller already has open,
        /// so the overlap check and this write happen in one transaction.
        /// </summary>
        public static int Insert(SqliteConnection connection, SqliteTransaction? transaction, int guestId, int roomId, DateTime checkIn, DateTime checkOut, string status, decimal totalPrice, string? notes)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO Reservations (GuestId, RoomId, CheckInDate, CheckOutDate, CreatedDate, Status, TotalPrice, Notes)
                VALUES ($guestId, $roomId, $checkIn, $checkOut, $createdDate, $status, $totalPrice, $notes);";

            command.Parameters.AddWithValue("$guestId", guestId);
            command.Parameters.AddWithValue("$roomId", roomId);
            command.Parameters.AddWithValue("$checkIn", Database.ToDateText(checkIn));
            command.Parameters.AddWithValue("$checkOut", Database.ToDateText(checkOut));
            command.Parameters.AddWithValue("$createdDate", Database.ToDateTimeText(DateTime.Now));
            command.Parameters.AddWithValue("$status", status);
            command.Parameters.AddWithValue("$totalPrice", (double)totalPrice);
            command.Parameters.AddWithValue("$notes", (object?)notes ?? DBNull.Value);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            command.ExecuteNonQuery();

            using SqliteCommand idCommand = connection.CreateCommand();
            idCommand.CommandText = "SELECT last_insert_rowid();";
            if (transaction != null)
            {
                idCommand.Transaction = transaction;
            }

            return Convert.ToInt32(idCommand.ExecuteScalar());
        }

        /// <summary>
        /// Changes the dates, notes and recalculated total of a reservation.
        /// The room and the guest are not changed by a modify.
        /// Returns true when a row was updated.
        /// </summary>
        public static bool UpdateDatesAndNotes(int reservationId, DateTime checkIn, DateTime checkOut, string? notes, decimal totalPrice)
        {
            using SqliteConnection connection = Database.OpenConnection();
            return UpdateDatesAndNotes(connection, null, reservationId, checkIn, checkOut, notes, totalPrice);
        }

        /// <summary>
        /// Changes the dates, notes and total using a connection and transaction the caller
        /// already has open, so the overlap check and this write stay in one transaction.
        /// </summary>
        public static bool UpdateDatesAndNotes(SqliteConnection connection, SqliteTransaction? transaction, int reservationId, DateTime checkIn, DateTime checkOut, string? notes, decimal totalPrice)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Reservations
                SET CheckInDate = $checkIn,
                    CheckOutDate = $checkOut,
                    Notes = $notes,
                    TotalPrice = $totalPrice
                WHERE ReservationId = $reservationId
                  AND Status = $reserved;";

            command.Parameters.AddWithValue("$checkIn", Database.ToDateText(checkIn));
            command.Parameters.AddWithValue("$checkOut", Database.ToDateText(checkOut));
            command.Parameters.AddWithValue("$notes", (object?)notes ?? DBNull.Value);
            command.Parameters.AddWithValue("$totalPrice", (double)totalPrice);
            command.Parameters.AddWithValue("$reservationId", reservationId);
            // Only a Reserved reservation may be changed, even if its status changed a moment ago.
            command.Parameters.AddWithValue("$reserved", ReservationStatuses.Reserved);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Changes the status of a reservation, for example to Checked In or Cancelled.
        /// Returns true when a row was updated.
        /// </summary>
        public static bool UpdateStatus(int reservationId, string status, string? requiredStatus = null)
        {
            using SqliteConnection connection = Database.OpenConnection();
            return UpdateStatus(connection, null, reservationId, status, requiredStatus);
        }

        /// <summary>
        /// Changes the status using a connection and transaction the caller already has open,
        /// so it can be grouped with the matching room status change in one transaction.
        /// When requiredStatus is given, the row is only changed if it still has that status,
        /// so two people pressing the same button at once cannot both succeed.
        /// </summary>
        public static bool UpdateStatus(SqliteConnection connection, SqliteTransaction? transaction, int reservationId, string status, string? requiredStatus = null)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Reservations
                SET Status = $status
                WHERE ReservationId = $reservationId
                  AND ($requiredStatus IS NULL OR Status = $requiredStatus);";

            command.Parameters.AddWithValue("$status", status);
            command.Parameters.AddWithValue("$reservationId", reservationId);
            command.Parameters.AddWithValue("$requiredStatus", (object?)requiredStatus ?? DBNull.Value);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Runs a prepared command and turns every row it returns into a ReservationDetails.
        /// </summary>
        private static List<ReservationDetails> ReadAll(SqliteCommand command)
        {
            var results = new List<ReservationDetails>();

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(ReadDetails(reader));
            }

            return results;
        }

        /// <summary>
        /// Turns the current row of a reader into a ReservationDetails. The column
        /// numbers match the order of DetailsColumns; dates are stored as text and
        /// parsed back here; Phone and Notes can be NULL.
        /// </summary>
        private static ReservationDetails ReadDetails(SqliteDataReader reader)
        {
            return new ReservationDetails
            {
                ReservationId = reader.GetInt32(0),
                GuestId = reader.GetInt32(1),
                GuestName = reader.GetString(2),
                Email = reader.GetString(3),
                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                RoomId = reader.GetInt32(5),
                RoomNumber = reader.GetString(6),
                RoomType = reader.GetString(7),
                CheckInDate = Database.ParseDateText(reader.GetString(8)),
                CheckOutDate = Database.ParseDateText(reader.GetString(9)),
                Status = reader.GetString(10),
                TotalPrice = (decimal)reader.GetDouble(11),
                Notes = reader.IsDBNull(12) ? null : reader.GetString(12),
                CreatedDate = DateTime.ParseExact(reader.GetString(13), CreatedDateFormat, CultureInfo.InvariantCulture)
            };
        }
    }
}
