namespace HotelManagementSystem_Solo.Models
{
    /// <summary>
    /// The four reservation statuses. The spaces in "Checked In" and "Checked Out" are part of
    /// the stored text, so these are plain string constants rather than an enum.
    /// </summary>
    public static class ReservationStatuses
    {
        public const string Reserved = "Reserved";
        public const string CheckedIn = "Checked In";
        public const string CheckedOut = "Checked Out";
        public const string Cancelled = "Cancelled";
    }

    /// <summary>
    /// One row of the Reservations table.
    /// </summary>
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; } = ReservationStatuses.Reserved;
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }
    }
}
