using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HotelManagementSystem_Solo.Models;
using HotelManagementSystem_Solo.Services;

namespace HotelManagementSystem_Solo
{
    /// <summary>
    /// Lets the user pick check-in and check-out dates and shows every room with a
    /// clear Available / Booked / Occupied label for those dates. Available rooms are
    /// listed first. Choosing an available room opens ReservationForm to book it.
    /// </summary>
    public partial class SearchRoomsForm : Form
    {
        // Date format used when showing dates in messages.
        private const string DateFormat = "ddd, MMM d, yyyy";

        // Colours used to mark each room's availability.
        private static readonly Color AvailableBack = Color.FromArgb(221, 241, 228);
        private static readonly Color AvailableText = Color.FromArgb(22, 101, 52);
        private static readonly Color BookedBack = Color.FromArgb(253, 236, 206);
        private static readonly Color BookedText = Color.FromArgb(146, 84, 0);
        private static readonly Color OccupiedBack = Color.FromArgb(250, 219, 216);
        private static readonly Color OccupiedText = Color.FromArgb(169, 50, 38);
        private static readonly Color UnavailableRowText = Color.FromArgb(140, 148, 145);

        // A bold line above the grid that says how many rooms are free for the dates.
        private readonly Label lblSummary = new Label();

        // Stops the date pickers from searching before the form has finished loading.
        private bool loaded;

        public SearchRoomsForm()
        {
            // Builds the controls laid out in SearchRoomsForm.Designer.cs.
            InitializeComponent();
        }

        // Sets default dates (today and tomorrow), builds the grid and shows the rooms straight away.
        private void SearchRoomsForm_Load(object sender, EventArgs e)
        {
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);

            lblSubtitle.Text = "Pick your dates. Rooms marked Available can be booked for the whole stay.";
            btnSearch.Text = "Refresh";

            // The summary sits in the gap between the date panel and the grid.
            lblSummary.AutoSize = false;
            lblSummary.Location = new Point(30, 188);
            lblSummary.Size = new Size(840, 22);
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSummary.ForeColor = Color.FromArgb(24, 58, 52);
            Controls.Add(lblSummary);

            BuildGrid();

            // There are no stubs for these, so they are wired up here in code.
            dgvRooms.SelectionChanged += dgvRooms_SelectionChanged;
            dgvRooms.CellDoubleClick += dgvRooms_CellDoubleClick;

            loaded = true;
            RunSearch();
        }

        /// <summary>
        /// Builds the room grid by hand so the columns read clearly and the
        /// internal RoomId never shows.
        /// </summary>
        private void BuildGrid()
        {
            dgvRooms.AutoGenerateColumns = false;
            dgvRooms.Columns.Clear();

            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAvailability", HeaderText = "Availability", FillWeight = 120 });
            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRoom", HeaderText = "Room", FillWeight = 60 });
            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colType", HeaderText = "Type", FillWeight = 85 });
            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrice", HeaderText = "Per night", FillWeight = 75 });
            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal", HeaderText = "Total for stay", FillWeight = 95 });
            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOccupancy", HeaderText = "Sleeps", FillWeight = 55 });
            dgvRooms.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDetails", HeaderText = "Details", FillWeight = 190 });

            foreach (DataGridViewColumn column in dgvRooms.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        // Runs when the check-in date changes.
        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            // Keep the stay at least one night long. Only the check-out date is
            // pushed forward, so the user can still move it back afterwards.
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }

            RunSearch();
        }

        // Runs when the check-out date changes: the list updates straight away.
        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            RunSearch();
        }

        // The Refresh button re-reads the rooms, for example after someone else books one.
        private void btnSearch_Click(object sender, EventArgs e)
        {
            RunSearch();
        }

        /// <summary>
        /// Validates the dates, then fills the grid with every room and its
        /// availability, and updates the summary line above the grid.
        /// </summary>
        private void RunSearch()
        {
            if (!loaded)
            {
                return;
            }

            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            OperationResult dates = RoomService.ValidateDates(checkIn, checkOut);
            if (!dates.Success)
            {
                ShowGrid(new List<RoomAvailability>(), checkIn, checkOut);
                lblSummary.Text = string.Empty;
                ShowMessage(dates.Message, true);
                return;
            }

            List<RoomAvailability> rooms = RoomService.GetRoomsForDates(checkIn, checkOut);
            ShowGrid(rooms, checkIn, checkOut);

            int free = 0;
            foreach (RoomAvailability room in rooms)
            {
                if (room.IsAvailable)
                {
                    free++;
                }
            }

            int nights = (checkOut - checkIn).Days;
            string nightText = nights == 1 ? "1 night" : $"{nights} nights";

            lblSummary.ForeColor = free > 0 ? AvailableText : OccupiedText;
            lblSummary.Text = $"{free} of {rooms.Count} rooms available  ·  {checkIn.ToString(DateFormat)} → {checkOut.ToString(DateFormat)}  ({nightText})";

            if (free == 0)
            {
                ShowMessage("Every room is taken for these dates. Try different dates.", true);
            }
            else
            {
                ShowMessage("Select a green Available room, then click Reserve (or double-click the row).", false);
            }
        }

        // Closes this window and returns to the main menu.
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Double-clicking an available room is a shortcut for Reserve.
        private void dgvRooms_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnReserve.Enabled)
            {
                btnReserve_Click(btnReserve, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Opens ReservationForm for the selected room and dates. If the reservation
        /// is saved, the list is refreshed so the booked room now shows as Booked.
        /// </summary>
        private void btnReserve_Click(object sender, EventArgs e)
        {
            RoomAvailability? selected = SelectedRoom();

            if (selected == null)
            {
                ShowMessage("Select a room first.", true);
                return;
            }

            if (!selected.IsAvailable)
            {
                ShowMessage($"Room {selected.Room.RoomNumber} is {selected.Status.ToLower()} for these dates. Pick a green Available room.", true);
                return;
            }

            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;
            Room room = selected.Room;

            using (var form = new ReservationForm(room, checkIn, checkOut))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    // Someone may have booked the room while the window was open.
                    RunSearch();
                    return;
                }
            }

            // A new reservation was saved. Find out its number so the user can
            // see which one it was, then refresh the list so the room that was
            // just taken shows as Booked for these dates.
            int newId = FindNewestReservationId(room.RoomId, checkIn);

            RunSearch();

            ShowMessage(newId > 0
                ? $"Reservation #{newId} created for room {room.RoomNumber}."
                : $"Reservation created for room {room.RoomNumber}.", false);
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
                if (details.RoomId == roomId
                    && details.CheckInDate == checkIn
                    && details.Status == ReservationStatuses.Reserved)
                {
                    return details.ReservationId;
                }
            }

            return 0;
        }

        /// <summary>
        /// The room in the row the user has selected, or null when nothing is selected.
        /// Each row keeps its RoomAvailability in the row's Tag.
        /// </summary>
        private RoomAvailability? SelectedRoom()
        {
            if (dgvRooms.CurrentRow == null)
            {
                return null;
            }

            return dgvRooms.CurrentRow.Tag as RoomAvailability;
        }

        // Enables or disables the Reserve button whenever the selected row changes.
        private void dgvRooms_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateReserveButton();
        }

        /// <summary>
        /// Reserve only works for a room that is Available for the chosen dates,
        /// and the button text says which room will be booked.
        /// </summary>
        private void UpdateReserveButton()
        {
            RoomAvailability? selected = SelectedRoom();

            btnReserve.Enabled = selected != null && selected.IsAvailable;
            btnReserve.Text = selected != null && selected.IsAvailable
                ? $"Reserve room {selected.Room.RoomNumber}"
                : "Reserve selected room";

            if (loaded && selected != null && !selected.IsAvailable)
            {
                ShowMessage($"Room {selected.Room.RoomNumber} is {selected.Status.ToLower()} for these dates and cannot be reserved.", true);
            }
        }

        /// <summary>
        /// Puts the rooms into the grid, available rooms first, each group in room
        /// number order. Unavailable rows are greyed out with a coloured label.
        /// </summary>
        private void ShowGrid(List<RoomAvailability> rooms, DateTime checkIn, DateTime checkOut)
        {
            dgvRooms.Rows.Clear();

            var ordered = new List<RoomAvailability>();
            ordered.AddRange(rooms.FindAll(r => r.IsAvailable));
            ordered.AddRange(rooms.FindAll(r => !r.IsAvailable));

            foreach (RoomAvailability item in ordered)
            {
                Room room = item.Room;
                decimal total = ReservationService.CalculateTotal(room, checkIn, checkOut);

                string label = item.IsAvailable ? "✔  Available" : item.Status == RoomAvailability.OccupiedText ? "✖  Occupied" : "✖  Booked";

                int index = dgvRooms.Rows.Add(
                    label,
                    room.RoomNumber,
                    room.RoomType,
                    $"${room.PricePerNight:0.00}",
                    $"${total:0.00}",
                    room.MaxOccupancy,
                    room.Details ?? string.Empty);

                DataGridViewRow row = dgvRooms.Rows[index];

                // Keep the whole item with its row so Reserve knows which room was picked.
                row.Tag = item;

                DataGridViewCell cell = row.Cells["colAvailability"];
                cell.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

                if (item.IsAvailable)
                {
                    cell.Style.BackColor = AvailableBack;
                    cell.Style.ForeColor = AvailableText;
                    cell.Style.SelectionBackColor = AvailableText;
                    cell.Style.SelectionForeColor = Color.White;
                }
                else
                {
                    bool occupied = item.Status == RoomAvailability.OccupiedText;
                    cell.Style.BackColor = occupied ? OccupiedBack : BookedBack;
                    cell.Style.ForeColor = occupied ? OccupiedText : BookedText;
                    cell.Style.SelectionBackColor = occupied ? OccupiedBack : BookedBack;
                    cell.Style.SelectionForeColor = occupied ? OccupiedText : BookedText;

                    row.DefaultCellStyle.ForeColor = UnavailableRowText;
                    row.DefaultCellStyle.SelectionForeColor = UnavailableRowText;
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 238, 237);
                }
            }

            // Start with the first available room selected (it is at the top).
            if (dgvRooms.Rows.Count > 0)
            {
                dgvRooms.CurrentCell = dgvRooms.Rows[0].Cells[0];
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
