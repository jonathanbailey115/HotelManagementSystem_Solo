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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
        }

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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
