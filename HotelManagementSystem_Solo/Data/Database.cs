using System;
using System.Globalization;
using System.IO;
using HotelManagementSystem_Solo.Models;
using HotelManagementSystem_Solo.Services;
using Microsoft.Data.Sqlite;

namespace HotelManagementSystem_Solo.Data
{
    /// <summary>
    /// Owns the SQLite file: where it lives, how connections are opened,
    /// and creating the tables and the demo data on first run.
    /// </summary>
    public static class Database
    {
        // SQLite has no date type, so dates are stored as text in these formats.
        // Year-first text sorts and compares correctly as plain strings.
        private const string DateFormat = "yyyy-MM-dd";
        private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// The full path of the database file: %LocalAppData%\HotelManagementSystem_Solo\hotel.db
        /// </summary>
        public static string FilePath { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HotelManagementSystem_Solo",
            "hotel.db");

        // Builds the connection string pointing at the database file.
        private static string ConnectionString => new SqliteConnectionStringBuilder
        {
            DataSource = FilePath
        }.ToString();

        /// <summary>
        /// Opens a connection to the database with foreign keys switched on.
        /// The caller owns the connection and should wrap it in a using block.
        /// </summary>
        public static SqliteConnection OpenConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();

            return connection;
        }

        /// <summary>
        /// Formats a date as yyyy-MM-dd so that text comparison sorts correctly.
        /// </summary>
        public static string ToDateText(DateTime value)
        {
            return value.Date.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formats a date and time as yyyy-MM-dd HH:mm:ss for the CreatedDate column.
        /// </summary>
        public static string ToDateTimeText(DateTime value)
        {
            return value.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Reads a yyyy-MM-dd value back into a DateTime.
        /// </summary>
        public static DateTime ParseDateText(string text)
        {
            return DateTime.ParseExact(text, DateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Creates the folder, the file, the tables, the indexes and the demo data.
        /// Safe to run on every launch: nothing is overwritten and the demo data is
        /// only added when the Users table is empty (the presentation demo data is
        /// added once, the first time this version runs).
        /// </summary>
        public static void Initialize()
        {
            string? folder = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            using SqliteConnection connection = OpenConnection();

            CreateTables(connection);
            CreateIndexes(connection);
            SeedIfEmpty(connection);
            SeedPresentationDemo(connection);
        }

        /// <summary>
        /// Creates the Users, Rooms and Reservations tables if they do not exist yet.
        /// CHECK constraints keep bad values (wrong role, status or dates) out of the data.
        /// </summary>
        private static void CreateTables(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
                    PasswordHash TEXT NOT NULL,
                    Role         TEXT NOT NULL CHECK (Role IN ('Guest','Clerk')),
                    GuestName    TEXT NOT NULL,
                    Email        TEXT NOT NULL UNIQUE COLLATE NOCASE,
                    Phone        TEXT
                );

                CREATE TABLE IF NOT EXISTS Rooms (
                    RoomId        INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoomNumber    TEXT NOT NULL UNIQUE,
                    RoomType      TEXT NOT NULL CHECK (RoomType IN ('Single','Double','Suite','Accessible')),
                    PricePerNight REAL NOT NULL CHECK (PricePerNight > 0),
                    MaxOccupancy  INTEGER NOT NULL CHECK (MaxOccupancy > 0),
                    RoomStatus    TEXT NOT NULL DEFAULT 'Available' CHECK (RoomStatus IN ('Available','Occupied')),
                    Details       TEXT
                );

                CREATE TABLE IF NOT EXISTS Reservations (
                    ReservationId INTEGER PRIMARY KEY AUTOINCREMENT,
                    GuestId       INTEGER NOT NULL REFERENCES Users(UserId),
                    RoomId        INTEGER NOT NULL REFERENCES Rooms(RoomId),
                    CheckInDate   TEXT NOT NULL,
                    CheckOutDate  TEXT NOT NULL,
                    CreatedDate   TEXT NOT NULL,
                    Status        TEXT NOT NULL CHECK (Status IN ('Reserved','Checked In','Checked Out','Cancelled')),
                    TotalPrice    REAL NOT NULL,
                    Notes         TEXT,
                    CHECK (CheckOutDate > CheckInDate)
                );";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Creates indexes that speed up the two most common lookups: finding
        /// overlapping reservations for a room, and listing one guest's reservations.
        /// </summary>
        private static void CreateIndexes(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                CREATE INDEX IF NOT EXISTS IX_Reservations_Room_Dates
                    ON Reservations (RoomId, CheckInDate, CheckOutDate);

                CREATE INDEX IF NOT EXISTS IX_Reservations_Guest
                    ON Reservations (GuestId);";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Adds the demo data, but only when the Users table is empty.
        /// </summary>
        private static void SeedIfEmpty(SqliteConnection connection)
        {
            using SqliteCommand countCommand = connection.CreateCommand();
            countCommand.CommandText = "SELECT COUNT(1) FROM Users;";
            long userCount = Convert.ToInt64(countCommand.ExecuteScalar());

            if (userCount > 0)
            {
                return;
            }

            SeedUsers(connection);
            SeedRooms(connection);
            SeedReservations(connection);
        }

        /// <summary>
        /// Adds the demo accounts: one clerk and two guests (passwords are hashed on insert).
        /// </summary>
        private static void SeedUsers(SqliteConnection connection)
        {
            InsertUser(connection, "clerk1", "password", Roles.Clerk, "Sam Carter", "clerk1@hotel.test", "555-0100");
            InsertUser(connection, "guest1", "password", Roles.Guest, "Alex Morgan", "alex.morgan@example.com", "555-0111");
            InsertUser(connection, "guest2", "password", Roles.Guest, "Jamie Rivera", "jamie.rivera@example.com", "555-0122");
        }

        /// <summary>
        /// Inserts one user. The password is hashed here and values go in as parameters.
        /// </summary>
        private static void InsertUser(SqliteConnection connection, string username, string password, string role, string guestName, string email, string phone)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Users (Username, PasswordHash, Role, GuestName, Email, Phone)
                VALUES ($username, $passwordHash, $role, $guestName, $email, $phone);";

            command.Parameters.AddWithValue("$username", username);
            command.Parameters.AddWithValue("$passwordHash", PasswordHasher.Hash(password));
            command.Parameters.AddWithValue("$role", role);
            command.Parameters.AddWithValue("$guestName", guestName);
            command.Parameters.AddWithValue("$email", email);
            command.Parameters.AddWithValue("$phone", phone);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Adds the ten demo rooms across the four room types.
        /// </summary>
        private static void SeedRooms(SqliteConnection connection)
        {
            InsertRoom(connection, "101", RoomTypes.Single, 89.00m, 1, "Queen bed, city view");
            InsertRoom(connection, "102", RoomTypes.Single, 89.00m, 1, "Queen bed, garden view");
            InsertRoom(connection, "103", RoomTypes.Double, 119.00m, 2, "Two double beds");
            InsertRoom(connection, "104", RoomTypes.Double, 119.00m, 2, "Two double beds, balcony");
            InsertRoom(connection, "105", RoomTypes.Accessible, 109.00m, 2, "Roll-in shower, wide doorways");
            InsertRoom(connection, "201", RoomTypes.Double, 129.00m, 3, "King bed plus sofa bed");
            InsertRoom(connection, "202", RoomTypes.Double, 129.00m, 3, "King bed plus sofa bed, balcony");
            InsertRoom(connection, "203", RoomTypes.Suite, 199.00m, 4, "Living area, kitchenette");
            InsertRoom(connection, "204", RoomTypes.Suite, 219.00m, 4, "Living area, two bathrooms");
            InsertRoom(connection, "205", RoomTypes.Accessible, 139.00m, 3, "Roll-in shower, king bed");
        }

        /// <summary>
        /// Inserts one room, always starting as Available. Price is stored as REAL,
        /// so the decimal is cast to double.
        /// </summary>
        private static void InsertRoom(SqliteConnection connection, string roomNumber, string roomType, decimal pricePerNight, int maxOccupancy, string details)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Rooms (RoomNumber, RoomType, PricePerNight, MaxOccupancy, RoomStatus, Details)
                VALUES ($roomNumber, $roomType, $pricePerNight, $maxOccupancy, $roomStatus, $details);";

            command.Parameters.AddWithValue("$roomNumber", roomNumber);
            command.Parameters.AddWithValue("$roomType", roomType);
            command.Parameters.AddWithValue("$pricePerNight", (double)pricePerNight);
            command.Parameters.AddWithValue("$maxOccupancy", maxOccupancy);
            command.Parameters.AddWithValue("$roomStatus", RoomStatuses.Available);
            command.Parameters.AddWithValue("$details", details);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Adds two sample reservations so the lists are not empty on first run.
        /// </summary>
        private static void SeedReservations(SqliteConnection connection)
        {
            int guest1Id = GetUserId(connection, "guest1");
            int guest2Id = GetUserId(connection, "guest2");
            int room101Id = GetRoomId(connection, "101");
            int room203Id = GetRoomId(connection, "203");

            DateTime today = DateTime.Today;

            // Dated relative to today so the demo never goes stale.
            InsertReservation(connection, guest1Id, room101Id, today.AddDays(7), 3);
            InsertReservation(connection, guest2Id, room203Id, today.AddDays(10), 2);
        }

        /// <summary>
        /// Inserts a reservation starting on checkIn and lasting the given number of
        /// nights; the total is worked out from the room's price. Reserved by default.
        /// </summary>
        private static void InsertReservation(SqliteConnection connection, int guestId, int roomId, DateTime checkIn, int nights,
            string status = ReservationStatuses.Reserved, string? notes = null, SqliteTransaction? transaction = null)
        {
            DateTime checkOut = checkIn.AddDays(nights);
            decimal totalPrice = GetTotalPrice(connection, roomId, nights, transaction);

            // A booking is made before the stay starts, so past stays get a past created date.
            DateTime created = checkIn.AddDays(-7) < DateTime.Now ? checkIn.AddDays(-7).AddHours(10) : DateTime.Now;

            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO Reservations (GuestId, RoomId, CheckInDate, CheckOutDate, CreatedDate, Status, TotalPrice, Notes)
                VALUES ($guestId, $roomId, $checkIn, $checkOut, $createdDate, $status, $totalPrice, $notes);";

            command.Parameters.AddWithValue("$guestId", guestId);
            command.Parameters.AddWithValue("$roomId", roomId);
            command.Parameters.AddWithValue("$checkIn", ToDateText(checkIn));
            command.Parameters.AddWithValue("$checkOut", ToDateText(checkOut));
            command.Parameters.AddWithValue("$createdDate", ToDateTimeText(created));
            command.Parameters.AddWithValue("$status", status);
            command.Parameters.AddWithValue("$totalPrice", (double)totalPrice);
            command.Parameters.AddWithValue("$notes", (object?)notes ?? DBNull.Value);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Adds extra demo guests and reservations in every status (Reserved, Checked In,
        /// Checked Out, Cancelled) for the presentation. Runs once: it does nothing when
        /// guest3 already exists. It also works on a database that is already in use:
        /// a Reserved or Checked In stay is only placed in a room that is free for those
        /// dates, so the demo data can never create a double booking.
        /// </summary>
        private static void SeedPresentationDemo(SqliteConnection connection)
        {
            using (SqliteCommand check = connection.CreateCommand())
            {
                check.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = 'guest3';";
                if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                {
                    return;
                }
            }

            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

            InsertDemoUser(connection, transaction, "guest3", "Taylor Brooks", "taylor.brooks@example.com", "555-0133");
            InsertDemoUser(connection, transaction, "guest4", "Jordan Lee", "jordan.lee@example.com", "555-0144");
            InsertDemoUser(connection, transaction, "guest5", "Priya Patel", "priya.patel@example.com", "555-0155");
            InsertDemoUser(connection, transaction, "guest6", "Marcus Johnson", "marcus.johnson@example.com", "555-0166");
            InsertDemoUser(connection, transaction, "guest7", "Emily Chen", "emily.chen@example.com", "555-0177");

            // Finished stays.
            AddDemoStay(connection, transaction, "guest1", new[] { "103" }, -20, 2, ReservationStatuses.CheckedOut, null);
            AddDemoStay(connection, transaction, "guest3", new[] { "102" }, -10, 3, ReservationStatuses.CheckedOut, "Late check-out requested");
            AddDemoStay(connection, transaction, "guest4", new[] { "204" }, -6, 3, ReservationStatuses.CheckedOut, "Anniversary trip");

            // Cancelled bookings (they no longer block their rooms).
            AddDemoStay(connection, transaction, "guest5", new[] { "201" }, 3, 2, ReservationStatuses.Cancelled, "Plans changed");
            AddDemoStay(connection, transaction, "guest2", new[] { "104" }, -2, 3, ReservationStatuses.Cancelled, null);

            // Guests staying right now (their rooms show as Occupied).
            AddDemoStay(connection, transaction, "guest6", new[] { "202", "201", "204" }, -1, 3, ReservationStatuses.CheckedIn, "Extra towels");
            AddDemoStay(connection, transaction, "guest7", new[] { "105", "205", "103" }, 0, 3, ReservationStatuses.CheckedIn, null);

            // Upcoming stays; guest5 arrives today so a clerk can demonstrate checking in.
            AddDemoStay(connection, transaction, "guest5", new[] { "205", "104", "103" }, 0, 2, ReservationStatuses.Reserved, "Arriving this evening");
            AddDemoStay(connection, transaction, "guest3", new[] { "104", "103", "102" }, 2, 3, ReservationStatuses.Reserved, null);
            AddDemoStay(connection, transaction, "guest4", new[] { "201", "202", "204" }, 14, 3, ReservationStatuses.Reserved, "Crib in the room, please");
            AddDemoStay(connection, transaction, "guest6", new[] { "102", "101", "103" }, 21, 1, ReservationStatuses.Reserved, null);

            transaction.Commit();
        }

        /// <summary>
        /// Inserts one demo guest with the password "password".
        /// </summary>
        private static void InsertDemoUser(SqliteConnection connection, SqliteTransaction transaction, string username, string guestName, string email, string phone)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT OR IGNORE INTO Users (Username, PasswordHash, Role, GuestName, Email, Phone)
                VALUES ($username, $passwordHash, $role, $guestName, $email, $phone);";
            command.Parameters.AddWithValue("$username", username);
            command.Parameters.AddWithValue("$passwordHash", PasswordHasher.Hash("password"));
            command.Parameters.AddWithValue("$role", Roles.Guest);
            command.Parameters.AddWithValue("$guestName", guestName);
            command.Parameters.AddWithValue("$email", email);
            command.Parameters.AddWithValue("$phone", phone);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Adds one demo stay. Checked Out and Cancelled stays never block a room, so they
        /// go straight into the first room listed. A Reserved or Checked In stay goes into
        /// the first listed room that is free for those dates (and, for Checked In, has no
        /// other guest checked in); if none is free, the stay is skipped.
        /// </summary>
        private static void AddDemoStay(SqliteConnection connection, SqliteTransaction transaction, string username,
            string[] rooms, int startOffsetDays, int nights, string status, string? notes)
        {
            int guestId = GetUserId(connection, username, transaction);
            if (guestId == 0)
            {
                return;
            }

            DateTime checkIn = DateTime.Today.AddDays(startOffsetDays);
            DateTime checkOut = checkIn.AddDays(nights);
            bool blocks = status == ReservationStatuses.Reserved || status == ReservationStatuses.CheckedIn;

            foreach (string roomNumber in rooms)
            {
                int roomId = GetRoomId(connection, roomNumber, transaction);
                if (roomId == 0)
                {
                    continue;
                }

                if (blocks && ReservationRepository.HasOverlap(connection, transaction, roomId, checkIn, checkOut, null))
                {
                    continue;
                }

                if (status == ReservationStatuses.CheckedIn
                    && ReservationRepository.HasOtherGuestCheckedIn(connection, transaction, roomId, -1))
                {
                    continue;
                }

                InsertReservation(connection, guestId, roomId, checkIn, nights, status, notes, transaction);

                if (status == ReservationStatuses.CheckedIn)
                {
                    RoomRepository.SetStatus(connection, transaction, roomId, RoomStatuses.Occupied);
                }

                return;
            }
        }

        /// <summary>
        /// Looks up a room's nightly price and returns price x nights, rounded to 2 decimals.
        /// </summary>
        private static decimal GetTotalPrice(SqliteConnection connection, int roomId, int nights, SqliteTransaction? transaction = null)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT PricePerNight FROM Rooms WHERE RoomId = $roomId;";
            command.Parameters.AddWithValue("$roomId", roomId);

            decimal pricePerNight = Convert.ToDecimal(command.ExecuteScalar());
            return Math.Round(pricePerNight * nights, 2);
        }

        /// <summary>
        /// Looks up a user's id from their username (used only while seeding).
        /// </summary>
        private static int GetUserId(SqliteConnection connection, string username, SqliteTransaction? transaction = null)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT UserId FROM Users WHERE Username = $username;";
            command.Parameters.AddWithValue("$username", username);
            object? result = command.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        /// <summary>
        /// Looks up a room's id from its room number (used only while seeding).
        /// </summary>
        private static int GetRoomId(SqliteConnection connection, string roomNumber, SqliteTransaction? transaction = null)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT RoomId FROM Rooms WHERE RoomNumber = $roomNumber;";
            command.Parameters.AddWithValue("$roomNumber", roomNumber);
            object? result = command.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
    }
}
