namespace HotelManagementSystem_Solo
{
    partial class ReservationForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlAccent = new Panel();
            pnlCard = new Panel();
            lblRoomCaption = new Label();
            lblRoom = new Label();
            lblGuestCaption = new Label();
            cboGuest = new ComboBox();
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            pnlDivider = new Panel();
            lblTotalCaption = new Label();
            lblTotalPrice = new Label();
            lblMessage = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(24, 58, 52);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(520, 70);
            pnlHeader.TabIndex = 6;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(133, 27);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reservation";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(214, 226, 221);
            lblSubtitle.Location = new Point(32, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(259, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Review the details, then save your changes.";
            // 
            // pnlAccent
            // 
            pnlAccent.BackColor = Color.FromArgb(184, 146, 74);
            pnlAccent.Location = new Point(0, 70);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(520, 4);
            pnlAccent.TabIndex = 7;
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(lblRoomCaption);
            pnlCard.Controls.Add(lblRoom);
            pnlCard.Controls.Add(lblGuestCaption);
            pnlCard.Controls.Add(cboGuest);
            pnlCard.Controls.Add(lblCheckIn);
            pnlCard.Controls.Add(dtpCheckIn);
            pnlCard.Controls.Add(lblCheckOut);
            pnlCard.Controls.Add(dtpCheckOut);
            pnlCard.Controls.Add(lblNotes);
            pnlCard.Controls.Add(txtNotes);
            pnlCard.Controls.Add(pnlDivider);
            pnlCard.Controls.Add(lblTotalCaption);
            pnlCard.Controls.Add(lblTotalPrice);
            pnlCard.Controls.Add(lblMessage);
            pnlCard.Location = new Point(30, 96);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(460, 470);
            pnlCard.TabIndex = 8;
            // 
            // lblRoomCaption
            // 
            lblRoomCaption.AutoSize = true;
            lblRoomCaption.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoomCaption.ForeColor = Color.FromArgb(100, 112, 108);
            lblRoomCaption.Location = new Point(24, 16);
            lblRoomCaption.Name = "lblRoomCaption";
            lblRoomCaption.Size = new Size(43, 17);
            lblRoomCaption.TabIndex = 9;
            lblRoomCaption.Text = "Room";
            // 
            // lblRoom
            // 
            lblRoom.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoom.ForeColor = Color.FromArgb(24, 58, 52);
            lblRoom.Location = new Point(24, 38);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(412, 28);
            lblRoom.TabIndex = 10;
            lblRoom.Text = "No room selected";
            lblRoom.TextAlign = ContentAlignment.MiddleLeft;
            lblRoom.Click += lblRoom_Click;
            // 
            // lblGuestCaption
            // 
            lblGuestCaption.AutoSize = true;
            lblGuestCaption.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGuestCaption.ForeColor = Color.FromArgb(24, 58, 52);
            lblGuestCaption.Location = new Point(24, 82);
            lblGuestCaption.Name = "lblGuestCaption";
            lblGuestCaption.Size = new Size(41, 17);
            lblGuestCaption.TabIndex = 11;
            lblGuestCaption.Text = "Guest";
            // 
            // cboGuest
            // 
            cboGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGuest.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboGuest.FormattingEnabled = true;
            cboGuest.Location = new Point(24, 104);
            cboGuest.Name = "cboGuest";
            cboGuest.Size = new Size(412, 28);
            cboGuest.TabIndex = 0;
            cboGuest.SelectedIndexChanged += cboGuest_SelectedIndexChanged;
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckIn.ForeColor = Color.FromArgb(24, 58, 52);
            lblCheckIn.Location = new Point(24, 150);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(87, 17);
            lblCheckIn.TabIndex = 12;
            lblCheckIn.Text = "Check-in date";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CalendarTitleBackColor = Color.FromArgb(24, 58, 52);
            dtpCheckIn.CalendarTitleForeColor = Color.White;
            dtpCheckIn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(24, 172);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(196, 27);
            dtpCheckIn.TabIndex = 1;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckOut.ForeColor = Color.FromArgb(24, 58, 52);
            lblCheckOut.Location = new Point(240, 150);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(96, 17);
            lblCheckOut.TabIndex = 13;
            lblCheckOut.Text = "Check-out date";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CalendarTitleBackColor = Color.FromArgb(24, 58, 52);
            dtpCheckOut.CalendarTitleForeColor = Color.White;
            dtpCheckOut.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(240, 172);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(196, 27);
            dtpCheckOut.TabIndex = 2;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.FromArgb(24, 58, 52);
            lblNotes.Location = new Point(24, 216);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(103, 17);
            lblNotes.TabIndex = 14;
            lblNotes.Text = "Notes (optional)";
            // 
            // txtNotes
            // 
            txtNotes.AcceptsReturn = true;
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNotes.Location = new Point(24, 238);
            txtNotes.MaxLength = 500;
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Late arrival, special requests, and so on";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(412, 80);
            txtNotes.TabIndex = 3;
            txtNotes.TextChanged += txtNotes_TextChanged;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(226, 232, 229);
            pnlDivider.Location = new Point(24, 336);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(412, 1);
            pnlDivider.TabIndex = 15;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCaption.ForeColor = Color.FromArgb(100, 112, 108);
            lblTotalCaption.Location = new Point(24, 350);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(69, 17);
            lblTotalCaption.TabIndex = 16;
            lblTotalCaption.Text = "Total price";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Font = new Font("Georgia", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalPrice.ForeColor = Color.FromArgb(24, 58, 52);
            lblTotalPrice.Location = new Point(24, 372);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(412, 30);
            lblTotalPrice.TabIndex = 17;
            lblTotalPrice.Text = "$0.00";
            lblTotalPrice.TextAlign = ContentAlignment.MiddleLeft;
            lblTotalPrice.Click += lblTotalPrice_Click;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = Color.FromArgb(169, 50, 38);
            lblMessage.Location = new Point(24, 414);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(412, 40);
            lblMessage.TabIndex = 18;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(24, 58, 52);
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(24, 58, 52);
            btnCancel.Location = new Point(90, 586);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(180, 44);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(24, 58, 52);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(290, 586);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(200, 44);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save reservation";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // ReservationForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 236, 233);
            CancelButton = btnCancel;
            ClientSize = new Size(520, 660);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(pnlCard);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReservationForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hotel Management System - Reservation";
            Load += ReservationForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlAccent;
        private Panel pnlCard;
        private Label lblRoomCaption;
        private Label lblRoom;
        private Label lblGuestCaption;
        private ComboBox cboGuest;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblNotes;
        private TextBox txtNotes;
        private Panel pnlDivider;
        private Label lblTotalCaption;
        private Label lblTotalPrice;
        private Label lblMessage;
        private Button btnCancel;
        private Button btnSave;
    }
}