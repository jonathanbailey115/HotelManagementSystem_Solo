namespace HotelManagementSystem_Solo
{
    partial class ReservationsForm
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
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlAccent = new Panel();
            pnlSearch = new Panel();
            lblSearchBy = new Label();
            cboSearchBy = new ComboBox();
            lblSearchFor = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            dgvReservations = new DataGridView();
            lblMessage = new Label();
            btnModify = new Button();
            btnCancelReservation = new Button();
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            btnClose = new Button();
            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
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
            pnlHeader.Size = new Size(1000, 70);
            pnlHeader.TabIndex = 10;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(143, 27);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reservations";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(214, 226, 221);
            lblSubtitle.Location = new Point(32, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(370, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Select a reservation to modify it, cancel it, or manage the stay.";
            // 
            // pnlAccent
            // 
            pnlAccent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAccent.BackColor = Color.FromArgb(184, 146, 74);
            pnlAccent.Location = new Point(0, 70);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(1000, 4);
            pnlAccent.TabIndex = 11;
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.Add(lblSearchBy);
            pnlSearch.Controls.Add(cboSearchBy);
            pnlSearch.Controls.Add(lblSearchFor);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnClear);
            pnlSearch.Location = new Point(30, 96);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(940, 80);
            pnlSearch.TabIndex = 12;
            // 
            // lblSearchBy
            // 
            lblSearchBy.AutoSize = true;
            lblSearchBy.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchBy.ForeColor = Color.FromArgb(24, 58, 52);
            lblSearchBy.Location = new Point(24, 10);
            lblSearchBy.Name = "lblSearchBy";
            lblSearchBy.Size = new Size(65, 17);
            lblSearchBy.TabIndex = 13;
            lblSearchBy.Text = "Search by";
            // 
            // cboSearchBy
            // 
            cboSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSearchBy.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboSearchBy.FormattingEnabled = true;
            cboSearchBy.Items.AddRange(new object[] { "Reservation ID", "Guest name", "Email address", "Phone number", "Room number", "Check-in date" });
            cboSearchBy.Location = new Point(24, 32);
            cboSearchBy.Name = "cboSearchBy";
            cboSearchBy.Size = new Size(200, 28);
            cboSearchBy.TabIndex = 0;
            cboSearchBy.SelectedIndexChanged += cboSearchBy_SelectedIndexChanged;
            // 
            // lblSearchFor
            // 
            lblSearchFor.AutoSize = true;
            lblSearchFor.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchFor.ForeColor = Color.FromArgb(24, 58, 52);
            lblSearchFor.Location = new Point(244, 10);
            lblSearchFor.Name = "lblSearchFor";
            lblSearchFor.Size = new Size(68, 17);
            lblSearchFor.TabIndex = 14;
            lblSearchFor.Text = "Search for";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(244, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type a name, ID, email, phone, room, or date";
            txtSearch.Size = new Size(340, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(24, 58, 52);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(604, 30);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(130, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(24, 58, 52);
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(24, 58, 52);
            btnClear.Location = new Point(746, 30);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 34);
            btnClear.TabIndex = 3;
            btnClear.Text = "Show all";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AllowUserToResizeRows = false;
            dataGridViewCellStyle16.BackColor = Color.FromArgb(246, 248, 247);
            dgvReservations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            dgvReservations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.BackgroundColor = Color.White;
            dgvReservations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReservations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.FromArgb(24, 58, 52);
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = Color.FromArgb(24, 58, 52);
            dataGridViewCellStyle17.SelectionForeColor = Color.White;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.False;
            dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvReservations.ColumnHeadersHeight = 36;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = Color.White;
            dataGridViewCellStyle18.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle18.ForeColor = Color.FromArgb(33, 43, 40);
            dataGridViewCellStyle18.SelectionBackColor = Color.FromArgb(214, 226, 221);
            dataGridViewCellStyle18.SelectionForeColor = Color.FromArgb(24, 58, 52);
            dataGridViewCellStyle18.WrapMode = DataGridViewTriState.False;
            dgvReservations.DefaultCellStyle = dataGridViewCellStyle18;
            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.GridColor = Color.FromArgb(226, 232, 229);
            dgvReservations.Location = new Point(30, 196);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowTemplate.Height = 30;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(940, 300);
            dgvReservations.TabIndex = 4;
            dgvReservations.CellContentClick += dgvReservations_CellContentClick;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblMessage.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = Color.FromArgb(100, 112, 108);
            lblMessage.Location = new Point(30, 504);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(940, 24);
            lblMessage.TabIndex = 15;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnModify
            // 
            btnModify.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModify.BackColor = Color.White;
            btnModify.Cursor = Cursors.Hand;
            btnModify.FlatAppearance.BorderColor = Color.FromArgb(24, 58, 52);
            btnModify.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnModify.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnModify.FlatStyle = FlatStyle.Flat;
            btnModify.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnModify.ForeColor = Color.FromArgb(24, 58, 52);
            btnModify.Location = new Point(30, 536);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(160, 44);
            btnModify.TabIndex = 5;
            btnModify.Text = "Modify";
            btnModify.UseVisualStyleBackColor = false;
            btnModify.Click += btnModify_Click;
            // 
            // btnCancelReservation
            // 
            btnCancelReservation.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelReservation.BackColor = Color.White;
            btnCancelReservation.Cursor = Cursors.Hand;
            btnCancelReservation.FlatAppearance.BorderColor = Color.FromArgb(169, 50, 38);
            btnCancelReservation.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 224, 220);
            btnCancelReservation.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 238, 236);
            btnCancelReservation.FlatStyle = FlatStyle.Flat;
            btnCancelReservation.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelReservation.ForeColor = Color.FromArgb(169, 50, 38);
            btnCancelReservation.Location = new Point(202, 536);
            btnCancelReservation.Name = "btnCancelReservation";
            btnCancelReservation.Size = new Size(190, 44);
            btnCancelReservation.TabIndex = 6;
            btnCancelReservation.Text = "Cancel reservation";
            btnCancelReservation.UseVisualStyleBackColor = false;
            btnCancelReservation.Click += btnCancelReservation_Click;
            // 
            // btnCheckIn
            // 
            btnCheckIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCheckIn.BackColor = Color.FromArgb(24, 58, 52);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnCheckIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(416, 536);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(150, 44);
            btnCheckIn.TabIndex = 7;
            btnCheckIn.Text = "Check in";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnCheckOut
            // 
            btnCheckOut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCheckOut.BackColor = Color.FromArgb(24, 58, 52);
            btnCheckOut.Cursor = Cursors.Hand;
            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnCheckOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckOut.ForeColor = Color.White;
            btnCheckOut.Location = new Point(578, 536);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(150, 44);
            btnCheckOut.TabIndex = 8;
            btnCheckOut.Text = "Check out";
            btnCheckOut.UseVisualStyleBackColor = false;
            btnCheckOut.Click += btnCheckOut_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(100, 112, 108);
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.FromArgb(24, 58, 52);
            btnClose.Location = new Point(820, 536);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 44);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // ReservationsForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 236, 233);
            ClientSize = new Size(1000, 610);
            Controls.Add(btnClose);
            Controls.Add(btnCheckOut);
            Controls.Add(btnCheckIn);
            Controls.Add(btnCancelReservation);
            Controls.Add(btnModify);
            Controls.Add(lblMessage);
            Controls.Add(dgvReservations);
            Controls.Add(pnlSearch);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1016, 649);
            Name = "ReservationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Management System - Reservations";
            Load += ReservationsForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlAccent;
        private Panel pnlSearch;
        private Label lblSearchBy;
        private ComboBox cboSearchBy;
        private Label lblSearchFor;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvReservations;
        private Label lblMessage;
        private Button btnModify;
        private Button btnCancelReservation;
        private Button btnCheckIn;
        private Button btnCheckOut;
        private Button btnClose;
    }
}