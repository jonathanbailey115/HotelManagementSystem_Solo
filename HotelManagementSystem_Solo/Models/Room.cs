namespace HotelManagementSystem_Solo.Models
{
    /// <summary>
    /// The room types allowed by the Rooms table.
    /// </summary>
    public static class RoomTypes
    {
        public const string Single = "Single";
        public const string Double = "Double";
        public const string Suite = "Suite";
        public const string Accessible = "Accessible";
    }

    /// <summary>
    /// The room statuses. Only Available and Occupied are ever stored; Unavailable is a
    /// result computed from overlapping reservations for a date range (see spec section 4).
    /// </summary>
    public static class RoomStatuses
    {
        public const string Available = "Available";
        public const string Occupied = "Occupied";
        public const string Unavailable = "Unavailable";
    }

    /// <summary>
    /// One row of the Rooms table.
    /// </summary>
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = RoomTypes.Single;
        public decimal PricePerNight { get; set; }
        public int MaxOccupancy { get; set; }
        public string RoomStatus { get; set; } = RoomStatuses.Available;
        public string? Details { get; set; }
    }
}
