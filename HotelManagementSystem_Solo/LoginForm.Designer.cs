namespace HotelManagementSystem_Solo
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            pnlAccent = new Panel();
            lblTitle = new Label();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblError = new Label();
            btnLogin = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1 (the white card)
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pnlAccent);
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblWelcome);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblUsername);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(lblPassword);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(lblError);
            panel1.Controls.Add(btnLogin);
            panel1.Location = new Point(30, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(360, 440);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // pnlAccent (thin brass strip along the top of the card)
            // 
            pnlAccent.BackColor = Color.FromArgb(184, 146, 74);
            pnlAccent.Dock = DockStyle.Top;
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(360, 6);
            pnlAccent.TabIndex = 9;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Georgia", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(24, 58, 52);
            lblTitle.Location = new Point(0, 34);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 38);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Hotel Management System";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(24, 58, 52);
            lblWelcome.Location = new Point(0, 76);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(360, 24);
            lblWelcome.TabIndex = 11;
            lblWelcome.Text = "Welcome back";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(100, 112, 108);
            lblSubtitle.Location = new Point(0, 102);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(360, 22);
            lblSubtitle.TabIndex = 12;
            lblSubtitle.Text = "Sign in to manage your reservation.";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(24, 58, 52);
            lblUsername.Location = new Point(40, 152);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(109, 17);
            lblUsername.TabIndex = 13;
            lblUsername.Text = "Username or email";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = SystemColors.WindowText;
            txtUsername.Location = new Point(40, 176);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username or email";
            txtUsername.Size = new Size(280, 27);
            txtUsername.TabIndex = 0;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(24, 58, 52);
            lblPassword.Location = new Point(40, 226);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(61, 17);
            lblPassword.TabIndex = 14;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(40, 250);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(280, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.FromArgb(169, 50, 38);
            lblError.Location = new Point(40, 296);
            lblError.Name = "lblError";
            lblError.Size = new Size(280, 34);
            lblError.TabIndex = 15;
            lblError.Text = "";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(24, 58, 52);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 346);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(280, 44);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 236, 233);
            ClientSize = new Size(420, 500);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Management System - Log in";
            Load += LoginForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel pnlAccent;
        private Label lblTitle;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblError;
        private Button btnLogin;
    }
}