namespace HotelManagementSystem_Solo
{
    partial class MainForm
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
            pnlHeader = new Panel();
            lblAppTitle = new Label();
            lblWelcome = new Label();
            btnLogout = new Button();
            pnlAccent = new Panel();
            lblPrompt = new Label();
            btnSearchRooms = new Button();
            lblSearchHint = new Label();
            btnViewReservations = new Button();
            lblReservationsHint = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(24, 58, 52);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(760, 90);
            pnlHeader.TabIndex = 3;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Georgia", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(30, 14);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(289, 27);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Hotel Management System";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(214, 226, 221);
            lblWelcome.Location = new Point(32, 52);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(64, 19);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(24, 58, 52);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(214, 226, 221);
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(620, 27);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 36);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(184, 146, 74);
            pnlAccent.Location = new Point(0, 90);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(760, 4);
            pnlAccent.TabIndex = 4;
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new Font("Georgia", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrompt.ForeColor = Color.FromArgb(24, 58, 52);
            lblPrompt.Location = new Point(60, 122);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(227, 21);
            lblPrompt.TabIndex = 5;
            lblPrompt.Text = "What would you like to do?";
            // 
            // btnSearchRooms
            // 
            btnSearchRooms.BackColor = Color.White;
            btnSearchRooms.Cursor = Cursors.Hand;
            btnSearchRooms.FlatAppearance.BorderColor = Color.FromArgb(200, 206, 203);
            btnSearchRooms.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnSearchRooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnSearchRooms.FlatStyle = FlatStyle.Flat;
            btnSearchRooms.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchRooms.ForeColor = Color.FromArgb(24, 58, 52);
            btnSearchRooms.Location = new Point(60, 164);
            btnSearchRooms.Name = "btnSearchRooms";
            btnSearchRooms.Size = new Size(300, 110);
            btnSearchRooms.TabIndex = 0;
            btnSearchRooms.Text = "Search rooms";
            btnSearchRooms.UseVisualStyleBackColor = false;
            btnSearchRooms.Click += btnSearchRooms_Click;
            // 
            // lblSearchHint
            // 
            lblSearchHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = Color.FromArgb(100, 112, 108);
            lblSearchHint.Location = new Point(60, 282);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Size = new Size(300, 40);
            lblSearchHint.TabIndex = 6;
            lblSearchHint.Text = "Find rooms that are free for your check-in and check-out dates, then reserve one.";
            lblSearchHint.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnViewReservations
            // 
            btnViewReservations.BackColor = Color.White;
            btnViewReservations.Cursor = Cursors.Hand;
            btnViewReservations.FlatAppearance.BorderColor = Color.FromArgb(200, 206, 203);
            btnViewReservations.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnViewReservations.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnViewReservations.FlatStyle = FlatStyle.Flat;
            btnViewReservations.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewReservations.ForeColor = Color.FromArgb(24, 58, 52);
            btnViewReservations.Location = new Point(400, 164);
            btnViewReservations.Name = "btnViewReservations";
            btnViewReservations.Size = new Size(300, 110);
            btnViewReservations.TabIndex = 1;
            btnViewReservations.Text = "View reservations";
            btnViewReservations.UseVisualStyleBackColor = false;
            btnViewReservations.Click += btnViewReservations_Click;
            // 
            // lblReservationsHint
            // 
            lblReservationsHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReservationsHint.ForeColor = Color.FromArgb(100, 112, 108);
            lblReservationsHint.Location = new Point(400, 282);
            lblReservationsHint.Name = "lblReservationsHint";
            lblReservationsHint.Size = new Size(300, 40);
            lblReservationsHint.TabIndex = 7;
            lblReservationsHint.Text = "Modify, cancel, check in, or check out of a reservation.";
            lblReservationsHint.TextAlign = ContentAlignment.TopCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 236, 233);
            ClientSize = new Size(760, 380);
            Controls.Add(lblReservationsHint);
            Controls.Add(btnViewReservations);
            Controls.Add(lblSearchHint);
            Controls.Add(btnSearchRooms);
            Controls.Add(lblPrompt);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Management System";
            Load += MainForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblAppTitle;
        private Label lblWelcome;
        private Button btnLogout;
        private Panel pnlAccent;
        private Label lblPrompt;
        private Button btnSearchRooms;
        private Label lblSearchHint;
        private Button btnViewReservations;
        private Label lblReservationsHint;
    }
}