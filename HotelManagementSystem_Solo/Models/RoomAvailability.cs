namespace HotelManagementSystem_Solo.Models
{
    /// <summary>
    /// A room together with whether it can be booked for the dates being searched.
    /// The Search rooms screen shows one row per room using this class.
    /// </summary>
    public class RoomAvailability
    {
        // Text shown in the Availability column.
        public const string AvailableText = "Available";
        public const string BookedText = "Booked";
        public const string OccupiedText = "Occupied";

        // The room itself.
        public Room Room { get; set; } = new Room();

        // True when no Reserved or Checked In stay overlaps the searched dates.
        public bool IsAvailable { get; set; }

        // Available, Booked (another reservation has those dates) or
        // Occupied (a guest who is checked in is using the room on those dates).
        public string Status { get; set; } = AvailableText;
    }
}
