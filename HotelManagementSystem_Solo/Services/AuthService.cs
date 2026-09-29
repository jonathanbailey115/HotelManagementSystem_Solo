using System.Collections.Generic;
using HotelManagementSystem_Solo.Data;
using HotelManagementSystem_Solo.Models;

namespace HotelManagementSystem_Solo.Services
{
    /// <summary>
    /// Checks who a user is. This class holds no password text beyond the
    /// hash it is given, and never says which half of a login was wrong.
    /// </summary>
    public static class AuthService
    {
        /// <summary>
        /// Signs a user in by username or email. Returns the user on success,
        /// or null when the name is unknown or the password is wrong.
        /// </summary>
        public static User? Login(string usernameOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            User? user = UserRepository.GetByUsernameOrEmail(usernameOrEmail.Trim());
            if (user == null)
            {
                return null;
            }

            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                return null;
            }

            return user;
        }

        /// <summary>
        /// Returns every Guest, for a Clerk choosing who to book for.
        /// A Guest may not list other guests, so this returns an empty list for them.
        /// </summary>
        public static List<User> GetAllGuests()
        {
            if (!Session.IsClerk)
            {
                return new List<User>();
            }

            return UserRepository.GetAllGuests();
        }
    }
}
