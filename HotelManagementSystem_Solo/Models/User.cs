namespace HotelManagementSystem_Solo.Models
{
    /// <summary>
    /// The two roles a user can have. These are the exact words stored in the Role column.
    /// </summary>
    public static class Roles
    {
        public const string Guest = "Guest";
        public const string Clerk = "Clerk";
    }

    /// <summary>
    /// One row of the Users table.
    /// </summary>
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = Roles.Guest;
        public string GuestName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
