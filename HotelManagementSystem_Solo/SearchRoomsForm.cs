using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using HotelManagementSystem_Solo.Models;
using HotelManagementSystem_Solo.Services;

namespace HotelManagementSystem_Solo
{
    /// <summary>
    /// Lets the user pick check-in and check-out dates, lists the rooms that are
    /// free for the whole stay, and opens ReservationForm to book the selected room.
    /// </summary>
    public partial class SearchRoomsForm : Form
    {
        // Date format used when showing dates in messages.
        private const string DateFormat = "yyyy-MM-dd";

        public SearchRoomsForm()
        {
            // Builds the controls laid out in SearchRoomsForm.Designer.cs.
            InitializeComponent();
        }

        // Sets default dates (today and tomorrow), builds the grid and wires up selection.
        private void SearchRoomsForm_Load(object sender, EventArgs e)
        {
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            BuildGrid();

            // There is no stub for this one, so it is wired up here in code.
            dgvRooms.SelectionChanged += dgvRooms_SelectionChanged;

            UpdateReserveButton();
        }

        /// <summary>
        /// Builds the room grid by hand so the columns read exactly as the spec
        /// says and the internal RoomId never shows.
        /// </summary>
        private void BuildGrid()
        {
            dgvRooms.AutoGenerateColumns = false;
            dgvRooms.Columns.Clear();

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRoom",
                HeaderText = "Room",
                Width = 90
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colType",
                HeaderText = "Type",
                Width = 110
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Price per night",
                Width = 130
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colOccupancy",
                HeaderText = "Max occupancy",
                Width = 130
            });

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDetails",
                HeaderText = "Details",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Runs when the check-in date changes.
        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            // Keep the stay at least one night long. Only the check-in date is
            // pushed forward, so the user can still move the check-out date back.
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }
        }

        // Designer-generated handler; dates are validated when Search is clicked.
        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Validates the dates, then fills the grid with the rooms that are free
        /// and tells the user how many were found (or why none were).
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            OperationResult dates = RoomService.ValidateDates(checkIn, checkOut);
            if (!dates.Success)
            {
                ShowGrid(new List<Room>());
                ShowMessage(dates.Message, true);
                return;
            }

            List<Room> rooms = RoomService.SearchAvailable(checkIn, checkOut);
            ShowGrid(rooms);

            int nights = (checkOut - checkIn).Days;

            if (rooms.Count == 0)
            {
                ShowMessage(
                    $"No rooms are free from {checkIn.ToString(DateFormat)} to {checkOut.ToString(DateFormat)}. Try different dates.",
                    false);
            }
            else
            {
                ShowMessage($"{rooms.Count} room(s) available for {nights} night(s).", false);
            }
        }

        // Closes this window and returns to the main menu.
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Opens ReservationForm for the selected room and dates. If the reservation
        /// is saved, the room list is refreshed so the booked room disappears.
        /// </summary>
        private void btnReserve_Click(object sender, EventArgs e)
        {
            Room? room = SelectedRoom();

            if (room == null)
            {
                ShowMessage("Select a room first.", true);
                return;
            }

            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            using (var form = new ReservationForm(room, checkIn, checkOut))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            // A new reservation was saved. Find out its number so the user can
            // see which one it was, then refresh the list so the room that was
            // just taken disappears for these dates.
            int newId = FindNewestReservationId(room.RoomId, checkIn);

            List<Room> refreshed = RoomService.SearchAvailable(checkIn, checkOut);
            ShowGrid(refreshed);

            if (newId > 0)
            {
                ShowMessage($"Reservation #{newId} created.", false);
            }
            else
            {
                ShowMessage("Reservation created.", false);
            }
        }

        /// <summary>
        /// Looks for the newest reservation on this room that starts on this date,
        /// so the message can name the reservation that was just created.
        /// </summary>
        private int FindNewestReservationId(int roomId, DateTime checkIn)
        {
            List<ReservationDetails> visible = ReservationService.GetVisibleReservations();

            foreach (ReservationDetails details in visible)
            {
                if (details.RoomId == roomId && details.CheckInDate == checkIn)
                {
                    return details.ReservationId;
                }
            }

            return 0;
        }

        /// <summary>
        /// The room in the row the user has selected, or null when nothing is selected.
        /// Each row keeps its Room in the row's Tag.
        /// </summary>
        private Room? SelectedRoom()
        {
            if (dgvRooms.CurrentRow == null)
            {
                return null;
            }

            return dgvRooms.CurrentRow.Tag as Room;
        }

        // Enables or disables the Reserve button whenever the selected row changes.
        private void dgvRooms_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateReserveButton();
        }

        /// <summary>
        /// Reserve only makes sense once a room is chosen.
        /// </summary>
        private void UpdateReserveButton()
        {
            btnReserve.Enabled = SelectedRoom() != null;
        }

        /// <summary>
        /// Puts the rooms into the grid, clearing whatever was there before.
        /// </summary>
        private void ShowGrid(List<Room> rooms)
        {
            dgvRooms.Rows.Clear();

            foreach (Room room in rooms)
            {
                int index = dgvRooms.Rows.Add(
                    room.RoomNumber,
                    room.RoomType,
                    $"${room.PricePerNight:0.00}",
                    room.MaxOccupancy,
                    room.Details ?? string.Empty);

                // Keep the whole room with its row so Reserve knows which one was picked.
                dgvRooms.Rows[index].Tag = room;
            }

            UpdateReserveButton();
        }

        // Shows a message under the grid: red for errors, grey for information.
        private void ShowMessage(string message, bool isError)
        {
            lblMessage.ForeColor = isError
                ? Color.FromArgb(169, 50, 38)
                : Color.FromArgb(100, 112, 108);

            lblMessage.Text = message;
        }

        // Designer-generated handler; the grid has no clickable cell content.
        private void dgvRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
