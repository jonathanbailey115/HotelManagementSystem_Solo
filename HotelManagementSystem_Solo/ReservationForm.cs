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
    public partial class ReservationForm : Form
    {
        private const string DateFormat = "yyyy-MM-dd";

        private Room? _room;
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

        private void ReservationForm_Load(object sender, EventArgs e)
        {
            bool isModify = _existing != null;

            lblTitle.Text = isModify ? "Modify reservation" : "New reservation";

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

        private void lblRoom_Click(object sender, EventArgs e)
        {

        }

        private void cboGuest_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void txtNotes_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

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
        /// Recalculates the total price for the dates on screen. If the dates do
        /// not make sense the total shows $0.00 and the reason is explained.
        /// </summary>
        private void UpdateTotal()
        {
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

            lblTotalPrice.Text = $"${total:0.00} ({nights} night(s))";
            ShowNeutral(string.Empty);
        }

        private int GetSelectedGuestId()
        {
            if (cboGuest.SelectedValue is int id)
            {
                return id;
            }

            return 0;
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(
                question,
                "Please confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ShowError(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(169, 50, 38);
            lblMessage.Text = message;
        }

        private void ShowNeutral(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(100, 112, 108);
            lblMessage.Text = message;
        }
    }
}
