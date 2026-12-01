namespace HotelManagementSystem_Solo.Models
{
    /// <summary>
    /// A reservation joined with its Guest and its Room. This is the shape the grids show.
    /// </summary>
    public class ReservationDetails
    {
        // --- Columns from the Reservations table ---
        public int ReservationId { get; set; }
        public int GuestId { get; set; }

        // --- Columns joined in from the Users table ---
        public string GuestName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }

        // --- Room columns joined in from the Rooms table ---
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;

        // --- Remaining Reservations columns ---
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
