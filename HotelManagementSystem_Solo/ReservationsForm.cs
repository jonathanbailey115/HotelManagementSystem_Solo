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
    /// Lists the reservations the signed in user may see and offers the actions
    /// Modify, Cancel, Check in and Check out. Clerks also get a search box.
    /// Which buttons are enabled depends on the selected reservation's status.
    /// </summary>
    public partial class ReservationsForm : Form
    {
        // Date format used when showing dates in the grid.
        private const string DateFormat = "yyyy-MM-dd";

        public ReservationsForm()
        {
            // Builds the controls laid out in ReservationsForm.Designer.cs.
            InitializeComponent();
        }

        // Builds the grid, adjusts the layout for Guests vs Clerks, and loads the list.
        private void ReservationsForm_Load(object sender, EventArgs e)
        {
            BuildGrid();

            // There is no stub for this one, so it is wired up here in code.
            dgvReservations.SelectionChanged += dgvReservations_SelectionChanged;

            if (cboSearchBy.Items.Count > 0)
            {
                cboSearchBy.SelectedIndex = 0;
            }

            if (Session.IsClerk)
            {
                // The clerk keeps the search card and the grid stays where it is.
                pnlSearch.Visible = true;
            }
            else
            {
                // A guest does not search, so hide the card and give the space
                // to the list instead. These numbers come from the designer.
                pnlSearch.Visible = false;
                dgvReservations.Location = new Point(30, 100);
                dgvReservations.Size = new Size(940, 410);

                // Only the front desk checks guests in and out, so a guest
                // does not see those buttons at all.
                btnCheckIn.Visible = false;
                btnCheckOut.Visible = false;
            }

            LoadVisible();
        }

        /// <summary>
        /// Builds the reservations grid by hand so the columns read exactly as the
        /// spec says and the internal GuestId and RoomId never show.
        /// </summary>
        private void BuildGrid()
        {
            dgvReservations.AutoGenerateColumns = false;
            dgvReservations.Columns.Clear();

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "Reservation ID",
                Width = 130
            });

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGuest",
                HeaderText = "Guest",
                Width = 170
            });

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRoom",
                HeaderText = "Room",
                Width = 90
            });

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCheckIn",
                HeaderText = "Check-in",
                Width = 120
            });

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCheckOut",
                HeaderText = "Check-out",
                Width = 120
            });

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                Width = 120
            });

            dgvReservations.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "Total price",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        /// <summary>
        /// Shows every reservation the signed in user is allowed to see.
        /// </summary>
        private void LoadVisible()
        {
            ShowReservations(ReservationService.GetVisibleReservations());
        }

        /// <summary>
        /// Puts the given reservations into the grid, replacing whatever was there,
        /// and keeps each reservation in its row's Tag.
        /// </summary>
        private void ShowReservations(List<ReservationDetails> reservations)
        {
            dgvReservations.Rows.Clear();

            foreach (ReservationDetails details in reservations)
            {
                int index = dgvReservations.Rows.Add(
                    details.ReservationId,
                    details.GuestName,
                    details.RoomNumber,
                    details.CheckInDate.ToString(DateFormat),
                    details.CheckOutDate.ToString(DateFormat),
                    details.Status,
                    $"${details.TotalPrice:0.00}");

                // Keep the whole reservation with its row so the buttons know
                // which one was picked.
                dgvReservations.Rows[index].Tag = details;

                // Colour the status so the state of each stay is easy to spot.
                DataGridViewCell status = dgvReservations.Rows[index].Cells["colStatus"];
                status.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                status.Style.ForeColor = StatusColour(details.Status);
                status.Style.SelectionForeColor = StatusColour(details.Status);
            }

            UpdateButtons();
        }

        // Clear any old message when the search field choice or text changes.
        private void cboSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearMessage();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ClearMessage();
        }

        /// <summary>
        /// Clerk only: validates the search, runs it and shows the matching reservations.
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!Session.IsClerk)
            {
                return;
            }

            string field = cboSearchBy.SelectedItem?.ToString() ?? string.Empty;
            string text = txtSearch.Text;

            // The service explains what is wrong with the search, for example
            // "Enter a valid date." or "Enter something to search for."
            OperationResult check = ReservationService.ValidateSearch(field, text);
            if (!check.Success)
            {
                ShowError(check.Message);
                return;
            }

            ShowReservations(ReservationService.Search(field, text));
            ShowMessage("Search finished.");
        }

        // Clears the search box and goes back to showing the full list.
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadVisible();
            ShowMessage("Showing everything you can see.");
        }

        // Designer-generated handler; the grid has no clickable cell content.
        private void dgvReservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Re-evaluates which action buttons are enabled when the selected row changes.
        private void dgvReservations_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtons();
        }

        /// <summary>
        /// The reservation in the row the user has selected, or null when nothing
        /// is selected. Each row keeps its ReservationDetails in the row's Tag.
        /// </summary>
        private ReservationDetails? SelectedReservation()
        {
            if (dgvReservations.CurrentRow == null)
            {
                return null;
            }

            return dgvReservations.CurrentRow.Tag as ReservationDetails;
        }

        /// <summary>
        /// Turns the action buttons on and off to match the selected reservation.
        /// Nothing selected means nothing is allowed. A Reserved reservation can be
        /// changed, cancelled or checked in. Only a Checked In reservation can be
        /// checked out. A finished or cancelled one cannot be touched.
        /// </summary>
        private void UpdateButtons()
        {
            ReservationDetails? selected = SelectedReservation();

            btnModify.Enabled = false;
            btnCancelReservation.Enabled = false;
            btnCheckIn.Enabled = false;
            btnCheckOut.Enabled = false;

            if (selected == null)
            {
                return;
            }

            if (selected.Status == ReservationStatuses.Reserved)
            {
                btnModify.Enabled = true;
                btnCancelReservation.Enabled = true;
                btnCheckIn.Enabled = Session.IsClerk;
            }
            else if (selected.Status == ReservationStatuses.CheckedIn)
            {
                btnCheckOut.Enabled = Session.IsClerk;
            }
        }

        // Green for Reserved, blue for Checked In, grey for Checked Out, red for Cancelled.
        private static Color StatusColour(string status)
        {
            if (status == ReservationStatuses.Reserved)
            {
                return Color.FromArgb(22, 101, 52);
            }

            if (status == ReservationStatuses.CheckedIn)
            {
                return Color.FromArgb(29, 78, 216);
            }

            if (status == ReservationStatuses.Cancelled)
            {
                return Color.FromArgb(169, 50, 38);
            }

            return Color.FromArgb(120, 128, 125);
        }

        // Shows an information message in grey.
        private void ShowMessage(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(100, 112, 108);
            lblMessage.Text = message;
        }

        // Shows an error message in red.
        private void ShowError(string message)
        {
            lblMessage.ForeColor = Color.FromArgb(169, 50, 38);
            lblMessage.Text = message;
        }

        // Empties the message label.
        private void ClearMessage()
        {
            lblMessage.Text = string.Empty;
        }

        // Opens ReservationForm in modify mode; reloads the list if changes were saved.
        private void btnModify_Click(object sender, EventArgs e)
        {
            ReservationDetails? selected = SelectedReservation();

            if (selected == null)
            {
                return;
            }

            using (var form = new ReservationForm(selected))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            LoadVisible();
            ShowMessage($"Reservation #{selected.ReservationId} updated.");
        }

        // Cancel, Check in and Check out all go through RunAction with their own
        // confirmation question and service method.
        private void btnCancelReservation_Click(object sender, EventArgs e)
        {
            RunAction(
                selected => $"Cancel reservation #{selected.ReservationId} for {selected.GuestName}?\n\nThis will make the room available again for those dates.",
                ReservationService.Cancel);
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            // Explain straight away (without a confirmation box) when today is
            // outside the stay, so the user knows why it cannot be checked in yet.
            ReservationDetails? selected = SelectedReservation();
            if (selected != null && !ReservationService.CanCheckInToday(selected))
            {
                ShowError(DateTime.Today < selected.CheckInDate.Date
                    ? $"Reservation #{selected.ReservationId} cannot be checked in until {selected.CheckInDate.ToString(DateFormat)}."
                    : $"Reservation #{selected.ReservationId} cannot be checked in because the stay ended on {selected.CheckOutDate.ToString(DateFormat)}.");
                return;
            }

            RunAction(
                selected => $"Check in reservation #{selected.ReservationId} for {selected.GuestName}?",
                ReservationService.CheckIn);
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            RunAction(
                selected => $"Check out reservation #{selected.ReservationId} for {selected.GuestName}?",
                ReservationService.CheckOut);
        }

        /// <summary>
        /// The shared body of cancel, check in and check out: ask first, then
        /// run the service, show what it said, and refresh the list.
        /// </summary>
        private void RunAction(Func<ReservationDetails, string> question, Func<int, OperationResult> run)
        {
            ReservationDetails? selected = SelectedReservation();

            if (selected == null)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                question(selected),
                "Please confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            OperationResult result = run(selected.ReservationId);

            // The list is refreshed either way, because a failed result can mean
            // the reservation is no longer there at all.
            LoadVisible();

            if (result.Success)
            {
                ShowMessage(result.Message);
            }
            else
            {
                ShowError(result.Message);
            }
        }

        // Closes this window and returns to the main menu.
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
