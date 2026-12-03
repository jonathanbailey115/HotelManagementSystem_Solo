using System;
using System.Collections.Generic;
using HotelManagementSystem_Solo.Models;
using Microsoft.Data.Sqlite;

namespace HotelManagementSystem_Solo.Data
{
    /// <summary>
    /// Reads and writes rows in the Rooms table. This class only runs SQL;
    /// it does not make any decisions about permissions or what a room may be used for.
    /// </summary>
    public static class RoomRepository
    {
        // The shared start of every query. The column order here must match
        // the indexes used in ReadRoom below.
        private const string SelectColumns = @"
            SELECT RoomId, RoomNumber, RoomType, PricePerNight, MaxOccupancy, RoomStatus, Details
            FROM Rooms";

        /// <summary>
        /// Finds a room by id. Returns null when there is no such room.
        /// </summary>
        public static Room? GetById(int roomId)
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = SelectColumns + @"
                WHERE RoomId = $roomId
                LIMIT 1;";
            command.Parameters.AddWithValue("$roomId", roomId);

            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadRoom(reader) : null;
        }

        /// <summary>
        /// Returns the rooms that have no Reserved or Checked In reservation overlapping
        /// the given dates, ordered by room number. A check-out equal to another
        /// reservation's check-in is allowed, so same-day turnover still shows the room.
        /// A room whose guest is still checked in is never returned for tonight.
        /// </summary>
        public static List<Room> GetAvailable(DateTime checkIn, DateTime checkOut)
        {
            var rooms = new List<Room>();
            foreach (RoomAvailability item in GetAllWithAvailability(checkIn, checkOut))
            {
                if (item.IsAvailable)
                {
                    rooms.Add(item.Room);
                }
            }

            return rooms;
        }

        /// <summary>
        /// Returns every room, ordered by room number, together with whether it can be booked
        /// for the given dates. A room is Occupied for those dates when a checked-in guest's stay
        /// overlaps them, Booked when a Reserved stay overlaps them, and Available otherwise.
        /// </summary>
        public static List<RoomAvailability> GetAllWithAvailability(DateTime checkIn, DateTime checkOut)
        {
            var rooms = new List<RoomAvailability>();

            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                SELECT r.RoomId, r.RoomNumber, r.RoomType, r.PricePerNight,
                       r.MaxOccupancy, r.RoomStatus, r.Details,
                       (SELECT COUNT(1) FROM Reservations x
                         WHERE x.RoomId = r.RoomId AND " + ReservationRepository.BlockingCondition("x") + @") AS Blocking,
                       (SELECT COUNT(1) FROM Reservations x
                         WHERE x.RoomId = r.RoomId AND x.Status = $checkedIn
                           AND " + ReservationRepository.BlockingCondition("x") + @") AS Occupied
                FROM Rooms r
                ORDER BY r.RoomNumber;";

            ReservationRepository.AddBlockingParameters(command, checkIn, checkOut);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long blocking = reader.GetInt64(7);
                long occupied = reader.GetInt64(8);

                rooms.Add(new RoomAvailability
                {
                    Room = ReadRoom(reader),
                    IsAvailable = blocking == 0,
                    Status = blocking == 0
                        ? RoomAvailability.AvailableText
                        : occupied > 0 ? RoomAvailability.OccupiedText : RoomAvailability.BookedText
                });
            }

            return rooms;
        }

        /// <summary>
        /// Sets the stored status of a room, for example to Occupied at check in.
        /// Returns true when a room was updated.
        /// </summary>
        public static bool SetStatus(int roomId, string status)
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteTransaction transaction = connection.BeginTransaction();

            bool updated = SetStatus(connection, transaction, roomId, status);
            transaction.Commit();
            return updated;
        }

        /// <summary>
        /// Sets the stored status of a room using a connection and transaction the caller
        /// already has open, so it can be grouped with other work in the same transaction.
        /// </summary>
        public static bool SetStatus(SqliteConnection connection, SqliteTransaction transaction, int roomId, string status)
        {
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Rooms
                SET RoomStatus = $status
                WHERE RoomId = $roomId;";
            command.Parameters.AddWithValue("$status", status);
            command.Parameters.AddWithValue("$roomId", roomId);

            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Turns the current row of a reader into a Room. The price is stored as REAL
        /// so it is converted back to decimal; Details can be NULL.
        /// </summary>
        private static Room ReadRoom(SqliteDataReader reader)
        {
            return new Room
            {
                RoomId = reader.GetInt32(0),
                RoomNumber = reader.GetString(1),
                RoomType = reader.GetString(2),
                PricePerNight = (decimal)reader.GetDouble(3),
                MaxOccupancy = reader.GetInt32(4),
                RoomStatus = reader.GetString(5),
                Details = reader.IsDBNull(6) ? null : reader.GetString(6)
            };
        }
    }
}
