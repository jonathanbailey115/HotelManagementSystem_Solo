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
    /// The sign-in window. It returns DialogResult.OK to Program.Main once a user
    /// has logged in successfully; closing it any other way ends the program.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            // Builds the controls laid out in LoginForm.Designer.cs.
            InitializeComponent();
        }

        // Designer-generated handler; nothing needs to happen when the form loads.
        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        // Hide the old error as soon as the user starts typing again.
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
        }

        // Hide the old error as soon as the user starts typing again.
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
        }

        /// <summary>
        /// Validates the boxes, asks AuthService to check the credentials, and on
        /// success stores the user in the Session and closes with DialogResult.OK.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (username.Length == 0 || txtPassword.Text.Length == 0)
            {
                lblError.Text = "Enter your username or email and your password.";
                return;
            }

            // The service never says which half was wrong, so we do not either.
            User? user = AuthService.Login(username, txtPassword.Text);

            if (user == null)
            {
                lblError.Text = "Invalid username or password.";
                return;
            }

            Session.SignIn(user);

            DialogResult = DialogResult.OK;
            Close();
        }

        // Designer-generated handler for the background panel; no custom painting is needed.
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
