namespace HotelManagementSystem_Solo
{
    partial class SearchRoomsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlAccent = new Panel();
            pnlSearch = new Panel();
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            btnSearch = new Button();
            dgvRooms = new DataGridView();
            lblMessage = new Label();
            btnBack = new Button();
            btnReserve = new Button();
            pnlHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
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
            pnlHeader.Size = new Size(900, 70);
            pnlHeader.TabIndex = 7;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 17F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(150, 27);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Search rooms";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(214, 226, 221);
            lblSubtitle.Location = new Point(32, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(387, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Choose your dates to see rooms that are free for the whole stay.";
            // 
            // pnlAccent
            // 
            pnlAccent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAccent.BackColor = Color.FromArgb(184, 146, 74);
            pnlAccent.Location = new Point(0, 70);
            pnlAccent.Name = "pnlAccent";
            pnlAccent.Size = new Size(900, 4);
            pnlAccent.TabIndex = 8;
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.Add(lblCheckIn);
            pnlSearch.Controls.Add(dtpCheckIn);
            pnlSearch.Controls.Add(lblCheckOut);
            pnlSearch.Controls.Add(dtpCheckOut);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Location = new Point(30, 96);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(840, 90);
            pnlSearch.TabIndex = 9;
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckIn.ForeColor = Color.FromArgb(24, 58, 52);
            lblCheckIn.Location = new Point(24, 14);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(87, 17);
            lblCheckIn.TabIndex = 10;
            lblCheckIn.Text = "Check-in date";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CalendarTitleBackColor = Color.FromArgb(24, 58, 52);
            dtpCheckIn.CalendarTitleForeColor = Color.White;
            dtpCheckIn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new Point(24, 38);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(200, 27);
            dtpCheckIn.TabIndex = 0;
            dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckOut.ForeColor = Color.FromArgb(24, 58, 52);
            lblCheckOut.Location = new Point(250, 14);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(96, 17);
            lblCheckOut.TabIndex = 11;
            lblCheckOut.Text = "Check-out date";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CalendarTitleBackColor = Color.FromArgb(24, 58, 52);
            dtpCheckOut.CalendarTitleForeColor = Color.White;
            dtpCheckOut.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new Point(250, 38);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(200, 27);
            dtpCheckOut.TabIndex = 1;
            dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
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
            btnSearch.Location = new Point(480, 33);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(160, 38);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Find rooms";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 248, 247);
            dgvRooms.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRooms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = Color.White;
            dgvRooms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 58, 52);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 58, 52);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRooms.ColumnHeadersHeight = 36;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 43, 40);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(214, 226, 221);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(24, 58, 52);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRooms.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRooms.EnableHeadersVisualStyles = false;
            dgvRooms.GridColor = Color.FromArgb(226, 232, 229);
            dgvRooms.Location = new Point(30, 210);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowTemplate.Height = 30;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(840, 246);
            dgvRooms.TabIndex = 3;
            dgvRooms.CellContentClick += dgvRooms_CellContentClick;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMessage.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = Color.FromArgb(100, 112, 108);
            lblMessage.Location = new Point(30, 472);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(430, 44);
            lblMessage.TabIndex = 12;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(24, 58, 52);
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 229);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 246, 244);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(24, 58, 52);
            btnBack.Location = new Point(474, 472);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(180, 44);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back to menu";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnReserve
            // 
            btnReserve.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnReserve.BackColor = Color.FromArgb(24, 58, 52);
            btnReserve.Cursor = Cursors.Hand;
            btnReserve.FlatAppearance.BorderSize = 0;
            btnReserve.FlatAppearance.MouseDownBackColor = Color.FromArgb(14, 36, 32);
            btnReserve.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 82, 74);
            btnReserve.FlatStyle = FlatStyle.Flat;
            btnReserve.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReserve.ForeColor = Color.White;
            btnReserve.Location = new Point(670, 472);
            btnReserve.Name = "btnReserve";
            btnReserve.Size = new Size(200, 44);
            btnReserve.TabIndex = 5;
            btnReserve.Text = "Reserve selected room";
            btnReserve.UseVisualStyleBackColor = false;
            btnReserve.Click += btnReserve_Click;
            // 
            // SearchRoomsForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 236, 233);
            ClientSize = new Size(900, 546);
            Controls.Add(btnReserve);
            Controls.Add(btnBack);
            Controls.Add(lblMessage);
            Controls.Add(dgvRooms);
            Controls.Add(pnlSearch);
            Controls.Add(pnlAccent);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(916, 585);
            Name = "SearchRoomsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Management System - Search rooms";
            Load += SearchRoomsForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlAccent;
        private Panel pnlSearch;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Button btnSearch;
        private DataGridView dgvRooms;
        private Label lblMessage;
        private Button btnBack;
        private Button btnReserve;
    }
}