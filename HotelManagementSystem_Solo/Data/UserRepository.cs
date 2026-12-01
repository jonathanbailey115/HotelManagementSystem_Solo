using System;
using System.Collections.Generic;
using HotelManagementSystem_Solo.Models;
using Microsoft.Data.Sqlite;

namespace HotelManagementSystem_Solo.Data
{
    /// <summary>
    /// Reads and writes rows in the Users table. This class only runs SQL;
    /// it does not make any decisions about permissions or what a user may do.
    /// </summary>
    public static class UserRepository
    {
        // The shared start of every query. The column order here must match
        // the indexes used in ReadUser below.
        private const string SelectColumns = @"
            SELECT UserId, Username, PasswordHash, Role, GuestName, Email, Phone
            FROM Users";

        /// <summary>
        /// Finds a user by username or by email, so logging in accepts either one.
        /// Returns null when nobody matches.
        /// </summary>
        public static User? GetByUsernameOrEmail(string usernameOrEmail)
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = SelectColumns + @"
                WHERE Username = $text OR Email = $text
                LIMIT 1;";
            command.Parameters.AddWithValue("$text", usernameOrEmail);

            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadUser(reader) : null;
        }

        /// <summary>
        /// Finds a user by id. Returns null when there is no such user.
        /// </summary>
        public static User? GetById(int userId)
        {
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = SelectColumns + @"
                WHERE UserId = $userId
                LIMIT 1;";
            command.Parameters.AddWithValue("$userId", userId);

            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadUser(reader) : null;
        }

        /// <summary>
        /// Returns every Guest, ordered by name, for the guest list on the reservation form.
        /// </summary>
        public static List<User> GetAllGuests()
        {
            var guests = new List<User>();

            using SqliteConnection connection = Database.OpenConnection();
            using SqliteCommand command = connection.CreateCommand();

            command.CommandText = SelectColumns + @"
                WHERE Role = $role
                ORDER BY GuestName;";
            command.Parameters.AddWithValue("$role", Roles.Guest);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                guests.Add(ReadUser(reader));
            }

            return guests;
        }

        /// <summary>
        /// Turns the current row of a reader into a User. Phone can be NULL in the database.
        /// </summary>
        private static User ReadUser(SqliteDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                Role = reader.GetString(3),
                GuestName = reader.GetString(4),
                Email = reader.GetString(5),
                Phone = reader.IsDBNull(6) ? null : reader.GetString(6)
            };
        }
    }
}
