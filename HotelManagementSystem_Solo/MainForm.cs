using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HotelManagementSystem_Solo.Models;
using HotelManagementSystem_Solo.Services;

namespace HotelManagementSystem_Solo
{
    /// <summary>
    /// The main menu shown after login. It greets the user and opens the room
    /// search and reservations screens, or logs the user out.
    /// </summary>
    public partial class MainForm : Form
    {
        public MainForm()
        {
            // Builds the controls laid out in MainForm.Designer.cs.
            InitializeComponent();
        }

        // Shows the welcome message for the signed in user.
        private void MainForm_Load(object sender, EventArgs e)
        {
            // The main menu is only shown after a successful login, so somebody is
            // always signed in by the time this runs.
            User? user = Session.CurrentUser;

            if (user == null)
            {
                return;
            }

            lblWelcome.Text = $"Welcome, {user.GuestName} ({user.Role})";
        }

        // Confirms, then signs out and closes this window.
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Log out of the Hotel Management System?",
                "Log out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            // Clearing the session is how Program.Main knows to show the login
            // window again instead of ending the program.
            Session.SignOut();
            Close();
        }

        // Opens the room search window as a dialog on top of the menu.
        private void btnSearchRooms_Click(object sender, EventArgs e)
        {
            using var form = new SearchRoomsForm();
            form.ShowDialog(this);
        }

        // Opens the reservations list window as a dialog on top of the menu.
        private void btnViewReservations_Click(object sender, EventArgs e)
        {
            using var form = new ReservationsForm();
            form.ShowDialog(this);
        }
    }
}
