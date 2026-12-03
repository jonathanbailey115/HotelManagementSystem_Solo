using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using HotelManagementSystem_Solo.Data;
using HotelManagementSystem_Solo.Models;
using HotelManagementSystem_Solo.Services;

namespace HotelManagementSystem_Solo
{
    /// <summary>
    /// The form used both to create a new reservation and to modify an existing one.
    /// Which mode it is in depends on the constructor used: _existing is null
    /// when creating and holds the reservation when modifying.
    /// </summary>
    public partial class ReservationForm : Form
    {
        // Date format used when showing dates in messages.
        private const string DateFormat = "yyyy-MM-dd";

        // The room being booked (set when creating; looked up lazily when modifying).
        private Room? _room;

        // The reservation being edited, or null when creating a new one.
        private ReservationDetails? _existing;

        /// <summary>
        /// Shows a guest in the guest box with their email next to their name.
        /// </summary>
        private class GuestChoice
        {
            public int UserId { get; set; }
            public string Text { get; set; } = string.Empty;

            public override string ToString() => Text;
        }

        /// <summary>
        /// Base constructor; the other two constructors chain to it so the
        /// designer controls are always built first.
        /// </summary>
        public ReservationForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Opens the form to create a new reservation for a room and dates.
        /// </summary>
        public ReservationForm(Room room, DateTime checkIn, DateTime checkOut)
            : this()
        {
            _room = room;
            dtpCheckIn.Value = checkIn;
            dtpCheckOut.Value = checkOut;
        }

        /// <summary>
        /// Opens the form to change an existing reservation. The room and the
        /// guest are not changed by a modify.
        /// </summary>
        public ReservationForm(ReservationDetails reservation)
            : this()
        {
            _existing = reservation;
            dtpCheckIn.Value = reservation.CheckInDate;
            dtpCheckOut.Value = reservation.CheckOutDate;
            txtNotes.Text = reservation.Notes ?? string.Empty;
        }

        // Sets the title, room label, guest box and total price for the current mode.
        private void ReservationForm_Load(object sender, EventArgs e)
        {
            bool isModify = _existing != null;

            lblTitle.Text = isModify ? "Modify reservation" : "New reservation";

            // A new stay cannot start in the past. (A modify keeps its original dates
            // on screen; ValidateDates explains if they need to move.)
            if (!isModify)
            {
                dtpCheckIn.MinDate = DateTime.Today;
                dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            }

            Room? room = GetRoom();
            if (room == null)
            {
                lblRoom.Text = "No room selected";
            }
            else
            {
                lblRoom.Text = $"Room {room.RoomNumber} - {room.RoomType}";
            }

            SetUpGuestBox(isModify);

            UpdateTotal();
        }

        /// <summary>
        /// Fills the guest box. A Clerk chooses any Guest; a Guest, and anybody
        /// editing an existing reservation, sees only one name and cannot change it.
        /// </summary>
        private void SetUpGuestBox(bool isModify)
        {
            var choices = new List<GuestChoice>();

            if (isModify)
            {
                if (_existing != null)
                {
                    choices.Add(new GuestChoice
                    {
                        UserId = _existing.GuestId,
                        Text = $"{_existing.GuestName} - {_existing.Email}"
                    });
                }
            }
            else if (Session.IsClerk)
            {
                foreach (User guest in AuthService.GetAllGuests())
                {
                    choices.Add(new GuestChoice
                    {
                        UserId = guest.UserId,
                        Text = $"{guest.GuestName} - {guest.Email}"
                    });
                }
            }
            else if (Session.CurrentUser != null)
            {
                choices.Add(new GuestChoice
                {
                    UserId = Session.CurrentUser.UserId,
                    Text = $"{Session.CurrentUser.GuestName} - {Session.CurrentUser.Email}"
                });
            }

            cboGuest.DisplayMember = "Text";
            cboGuest.ValueMember = "UserId";
            cboGuest.DataSource = choices;

            if (choices.Count > 0)
            {
                cboGuest.SelectedIndex = 0;
            }

            // Only a Clerk booking for somebody else may pick a different guest.
            cboGuest.Enabled = !isModify && Session.IsClerk;
        }

        /// <summary>
        /// The room this form is working with. In modify mode the room is looked
        /// up by id, because a modify never changes the room.
        /// </summary>
        private Room? GetRoom()
        {
            if (_room != null)
            {
                return _room;
            }

            if (_existing != null)
            {
                _room = RoomRepository.GetById(_existing.RoomId);
            }

            return _room;
        }

        // Designer-generated handler; the label is display only.
        private void lblRoom_Click(object sender, EventArgs e)
        {

        }

        // The total does not depend on the guest, but refreshing keeps the form consistent.
        private void cboGuest_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        // Changing either date changes the number of nights, so recalculate the price.
        // Moving check-in onto or past check-out pushes check-out one night later.
        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.Date.AddDays(1);
            }

            UpdateTotal();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        // Designer-generated handler; the notes are read when Save is clicked.
        private void txtNotes_TextChanged(object sender, EventArgs e)
        {

        }

        // Designer-generated handler; the label is display only.
        private void lblTotalPrice_Click(object sender, EventArgs e)
        {

        }

        // Nothing to do here: the Cancel button's DialogResult is set to Cancel in the
        // designer, which closes the form automatically without saving.
        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Validates the form, asks the user to confirm, then calls the service to
        /// create (new reservation) or modify (existing one). The form only closes
        /// with DialogResult.OK when the service reports success; otherwise the
        /// error is shown and the user can fix it.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            OperationResult dates = RoomService.ValidateDates(checkIn, checkOut);
            if (!dates.Success)
            {
                ShowError(dates.Message);
                return;
            }

            Room? room = GetRoom();
            if (room == null)
            {
                ShowError("That room could not be found.");
                return;
            }

            int guestId = GetSelectedGuestId();
            if (guestId <= 0)
            {
                ShowError("Choose a guest for this reservation.");
                return;
            }

            decimal total = ReservationService.CalculateTotal(room, checkIn, checkOut);
            string notes = txtNotes.Text;

            // Ask before doing anything that writes to the database.
            if (_existing == null)
            {
                string question =
                    $"Reserve Room {room.RoomNumber} from {checkIn.ToString(DateFormat)} " +
                    $"to {checkOut.ToString(DateFormat)} for ${total:0.00}?";

                if (!Confirm(question))
                {
                    return;
                }

                OperationResult created = ReservationService.Create(guestId, room.RoomId, checkIn, checkOut, notes);

                if (!created.Success)
                {
                    ShowError(created.Message);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (!Confirm($"Save changes to reservation #{_existing.ReservationId}?"))
            {
                return;
            }

            OperationResult updated = ReservationService.Modify(_existing.ReservationId, checkIn, checkOut, notes);

            if (!updated.Success)
            {
                ShowError(updated.Message);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Recalculates the total price for the dates on screen and checks straight
        /// away whether the room is free for them. Save is only enabled when the
        /// dates are valid and the room is free; otherwise the reason is shown in red.
        /// Create and Modify still re-check when Save is clicked.
        /// </summary>
        private void UpdateTotal()
        {
            btnSave.Enabled = false;

            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            OperationResult dates = RoomService.ValidateDates(checkIn, checkOut);
            if (!dates.Success)
            {
                lblTotalPrice.Text = "$0.00";
                ShowError(dates.Message);
                return;
            }

            Room? room = GetRoom();
            if (room == null)
            {
                lblTotalPrice.Text = "$0.00";
                ShowError("That room could not be found.");
                return;
            }

            int nights = (checkOut - checkIn).Days;
            decimal total = ReservationService.CalculateTotal(room, checkIn, checkOut);

            lblTotalPrice.Text = $"${total:0.00} ({(nights == 1 ? "1 night" : nights + " nights")})";

            // When modifying, the reservation's own dates do not count as a clash.
            int? ignoreId = _existing?.ReservationId;
            if (!ReservationService.IsRoomFree(room.RoomId, checkIn, checkOut, ignoreId))
            {
                ShowError($"Room {room.RoomNumber} is already booked or occupied for some of these dates. Choose different dates.");
                return;
            }

            btnSave.Enabled = true;
            ShowAvailable($"Room {room.RoomNumber} is available for these dates.");
        }

        // Shows a message in green to say the room is free.
        private void ShowAvailable(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(22, 101, 52);
            lblMessage.Text = message;
        }

        /// <summary>
        /// The id of the guest chosen in the box, or 0 when nothing valid is selected.
        /// </summary>
        private int GetSelectedGuestId()
        {
            if (cboGuest.SelectedValue is int id)
            {
                return id;
            }

            return 0;
        }

        /// <summary>
        /// Shows a Yes/No question and returns true only if the user chose Yes.
        /// </summary>
        private bool Confirm(string question)
        {
            return MessageBox.Show(
                question,
                "Please confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Shows a message in red under the form.
        private void ShowError(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(169, 50, 38);
            lblMessage.Text = message;
        }

        // Shows a message in the normal grey colour (also used to clear the message).
        private void ShowNeutral(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(100, 112, 108);
            lblMessage.Text = message;
        }
    }
}
