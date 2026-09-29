using HotelManagementSystem_Solo.Models;

namespace HotelManagementSystem_Solo.Services
{
    /// <summary>
    /// Remembers who is logged in. The services read this to decide what the
    /// current user is allowed to do, so permissions are not just a UI concern.
    /// </summary>
    public static class Session
    {
        /// <summary>
        /// The user who is logged in right now, or null when nobody is.
        /// </summary>
        public static User? CurrentUser { get; private set; }

        /// <summary>
        /// True when somebody is logged in.
        /// </summary>
        public static bool IsLoggedIn => CurrentUser != null;

        /// <summary>
        /// True when the logged in user is a Clerk. Clerks can manage every
        /// reservation; a Guest can only manage their own.
        /// </summary>
        public static bool IsClerk => CurrentUser != null && CurrentUser.Role == Roles.Clerk;

        /// <summary>
        /// Called after a successful login.
        /// </summary>
        public static void SignIn(User user)
        {
            CurrentUser = user;
        }

        /// <summary>
        /// Called on log out so the next person starts from a clean session.
        /// </summary>
        public static void SignOut()
        {
            CurrentUser = null;
        }
    }
}
