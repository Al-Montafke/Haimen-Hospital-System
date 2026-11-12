namespace Haimen_Hospital_System
{
    partial class DoctorHomeView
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tblRoot = new TableLayoutPanel();
            noticeLetters = new NoticeCard();
            pnlHomeHeader = new Panel();
            flowHomeHeader = new FlowLayoutPanel();
            lblHomeHeader = new Label();
            lblHomeSub = new Label();
            tblStats = new TableLayoutPanel();
            tileToday = new CardPanel();
            lblStatToday = new Label();
            lblStatTodayCaption = new Label();
            lblStatTodayHint = new Label();
            tileRecords = new CardPanel();
            lblStatRecords = new Label();
            lblStatRecordsCaption = new Label();
            lblStatRecordsHint = new Label();
            tileSeen = new CardPanel();
            lblStatSeen = new Label();
            lblStatSeenCaption = new Label();
            lblStatSeenHint = new Label();
            tileFree = new CardPanel();
            lblStatFree = new Label();
            lblStatFreeCaption = new Label();
            lblStatFreeHint = new Label();
            identityBlockHome = new IdentityBlockView();
            tblSections = new TableLayoutPanel();
            pnlApptSection = new TableLayoutPanel();
            lblAppointmentsCaption = new Label();
            flowAppointments = new FlowLayoutPanel();
            appointmentCardSample1 = new AppointmentCardView();
            appointmentCardSample2 = new AppointmentCardView();
            pnlRecordsSection = new TableLayoutPanel();
            lblRecordsCaption = new Label();
            flowRecords = new FlowLayoutPanel();
            recordCardSample1 = new RecordCardView();
            recordCardSample2 = new RecordCardView();
            tblRoot.SuspendLayout();
            pnlHomeHeader.SuspendLayout();
            flowHomeHeader.SuspendLayout();
            tblStats.SuspendLayout();
            tileToday.SuspendLayout();
            tileRecords.SuspendLayout();
            tileSeen.SuspendLayout();
            tileFree.SuspendLayout();
            tblSections.SuspendLayout();
            pnlApptSection.SuspendLayout();
            flowAppointments.SuspendLayout();
            pnlRecordsSection.SuspendLayout();
            flowRecords.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.Transparent;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 4;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(pnlHomeHeader, 0, 0);
            tblRoot.Controls.Add(tblStats, 0, 1);
            tblRoot.Controls.Add(identityBlockHome, 0, 2);
            tblRoot.Controls.Add(tblSections, 0, 3);
            tblRoot.Name = "tblRoot";
            tblRoot.TabIndex = 0;
            //
            // pnlHomeHeader
            //
            pnlHomeHeader.Dock = DockStyle.Fill;
            pnlHomeHeader.BackColor = Color.Transparent;
            pnlHomeHeader.Margin = new Padding(0, 0, 0, 0);
            pnlHomeHeader.Controls.Add(flowHomeHeader);
            pnlHomeHeader.Name = "pnlHomeHeader";
            pnlHomeHeader.TabIndex = 1;
            //
            // flowHomeHeader
            //
            flowHomeHeader.Dock = DockStyle.Fill;
            flowHomeHeader.BackColor = Color.Transparent;
            flowHomeHeader.FlowDirection = FlowDirection.TopDown;
            flowHomeHeader.Margin = new Padding(0, 0, 0, 0);
            flowHomeHeader.WrapContents = false;
            flowHomeHeader.Controls.Add(lblHomeHeader);
            flowHomeHeader.Controls.Add(lblHomeSub);
            flowHomeHeader.Name = "flowHomeHeader";
            flowHomeHeader.TabIndex = 2;
            //
            // lblHomeHeader
            //
            lblHomeHeader.AutoSize = true;
            lblHomeHeader.BackColor = Color.Transparent;
            lblHomeHeader.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblHomeHeader.ForeColor = Color.FromArgb(43, 45, 66);
            lblHomeHeader.Margin = new Padding(0, 0, 0, 2);
            lblHomeHeader.Text = "Doctor overview";
            lblHomeHeader.Name = "lblHomeHeader";
            lblHomeHeader.TabIndex = 3;
            //
            // lblHomeSub
            //
            lblHomeSub.AutoSize = true;
            lblHomeSub.BackColor = Color.Transparent;
            lblHomeSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblHomeSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblHomeSub.Margin = new Padding(2, 0, 0, 0);
            lblHomeSub.Text = "Your day at a glance.";
            lblHomeSub.Name = "lblHomeSub";
            lblHomeSub.TabIndex = 4;
            //
            // tblStats
            //
            tblStats.Dock = DockStyle.Fill;
            tblStats.BackColor = Color.Transparent;
            tblStats.Margin = new Padding(0, 8, 0, 0);
            tblStats.ColumnCount = 4;
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.RowCount = 1;
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblStats.Controls.Add(tileToday, 0, 0);
            tblStats.Controls.Add(tileRecords, 1, 0);
            tblStats.Controls.Add(tileSeen, 2, 0);
            tblStats.Controls.Add(tileFree, 3, 0);
            tblStats.Name = "tblStats";
            tblStats.TabIndex = 5;
            //
            // tileToday
            //
            tileToday.Dock = DockStyle.Fill;
            tileToday.BackColor = Color.Transparent;
            tileToday.Margin = new Padding(0, 0, 4, 0);
            tileToday.Padding = new Padding(20, 12, 14, 16);
            tileToday.Controls.Add(lblStatToday);
            tileToday.Controls.Add(lblStatTodayCaption);
            tileToday.Controls.Add(lblStatTodayHint);
            tileToday.Name = "tileToday";
            tileToday.TabIndex = 6;
            //
            // lblStatToday
            //
            lblStatToday.BackColor = Color.Transparent;
            lblStatToday.Dock = DockStyle.Fill;
            lblStatToday.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatToday.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatToday.Text = "2";
            lblStatToday.TextAlign = ContentAlignment.MiddleLeft;
            lblStatToday.Name = "lblStatToday";
            lblStatToday.TabIndex = 7;
            //
            // lblStatTodayCaption
            //
            lblStatTodayCaption.Dock = DockStyle.Top;
            lblStatTodayCaption.BackColor = Color.Transparent;
            lblStatTodayCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatTodayCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatTodayCaption.Size = new Size(100, 20);
            lblStatTodayCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatTodayCaption.Text = "TODAY'S APPOINTMENTS";
            lblStatTodayCaption.Name = "lblStatTodayCaption";
            lblStatTodayCaption.TabIndex = 8;
            //
            // lblStatTodayHint
            //
            lblStatTodayHint.Dock = DockStyle.Bottom;
            lblStatTodayHint.BackColor = Color.Transparent;
            lblStatTodayHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatTodayHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatTodayHint.Size = new Size(100, 20);
            lblStatTodayHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatTodayHint.Text = "On your list";
            lblStatTodayHint.Name = "lblStatTodayHint";
            lblStatTodayHint.TabIndex = 9;
            //
            // tileRecords
            //
            tileRecords.Dock = DockStyle.Fill;
            tileRecords.BackColor = Color.Transparent;
            tileRecords.Margin = new Padding(0, 0, 4, 0);
            tileRecords.Padding = new Padding(20, 12, 14, 16);
            tileRecords.Controls.Add(lblStatRecords);
            tileRecords.Controls.Add(lblStatRecordsCaption);
            tileRecords.Controls.Add(lblStatRecordsHint);
            tileRecords.Name = "tileRecords";
            tileRecords.TabIndex = 10;
            //
            // lblStatRecords
            //
            lblStatRecords.BackColor = Color.Transparent;
            lblStatRecords.Dock = DockStyle.Fill;
            lblStatRecords.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatRecords.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatRecords.Text = "2";
            lblStatRecords.TextAlign = ContentAlignment.MiddleLeft;
            lblStatRecords.Name = "lblStatRecords";
            lblStatRecords.TabIndex = 11;
            //
            // lblStatRecordsCaption
            //
            lblStatRecordsCaption.Dock = DockStyle.Top;
            lblStatRecordsCaption.BackColor = Color.Transparent;
            lblStatRecordsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatRecordsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRecordsCaption.Size = new Size(100, 20);
            lblStatRecordsCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatRecordsCaption.Text = "RECENT RECORDS";
            lblStatRecordsCaption.Name = "lblStatRecordsCaption";
            lblStatRecordsCaption.TabIndex = 12;
            //
            // lblStatRecordsHint
            //
            lblStatRecordsHint.Dock = DockStyle.Bottom;
            lblStatRecordsHint.BackColor = Color.Transparent;
            lblStatRecordsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatRecordsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRecordsHint.Size = new Size(100, 20);
            lblStatRecordsHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatRecordsHint.Text = "Updated this week";
            lblStatRecordsHint.Name = "lblStatRecordsHint";
            lblStatRecordsHint.TabIndex = 13;
            //
            // tileSeen
            //
            tileSeen.Dock = DockStyle.Fill;
            tileSeen.BackColor = Color.Transparent;
            tileSeen.Margin = new Padding(0, 0, 4, 0);
            tileSeen.Padding = new Padding(20, 12, 14, 16);
            tileSeen.Controls.Add(lblStatSeen);
            tileSeen.Controls.Add(lblStatSeenCaption);
            tileSeen.Controls.Add(lblStatSeenHint);
            tileSeen.Name = "tileSeen";
            tileSeen.TabIndex = 14;
            //
            // lblStatSeen
            //
            lblStatSeen.BackColor = Color.Transparent;
            lblStatSeen.Dock = DockStyle.Fill;
            lblStatSeen.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatSeen.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatSeen.Text = "12";
            lblStatSeen.TextAlign = ContentAlignment.MiddleLeft;
            lblStatSeen.Name = "lblStatSeen";
            lblStatSeen.TabIndex = 15;
            //
            // lblStatSeenCaption
            //
            lblStatSeenCaption.Dock = DockStyle.Top;
            lblStatSeenCaption.BackColor = Color.Transparent;
            lblStatSeenCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatSeenCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatSeenCaption.Size = new Size(100, 20);
            lblStatSeenCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatSeenCaption.Text = "PATIENTS SEEN";
            lblStatSeenCaption.Name = "lblStatSeenCaption";
            lblStatSeenCaption.TabIndex = 16;
            //
            // lblStatSeenHint
            //
            lblStatSeenHint.Dock = DockStyle.Bottom;
            lblStatSeenHint.BackColor = Color.Transparent;
            lblStatSeenHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatSeenHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatSeenHint.Size = new Size(100, 20);
            lblStatSeenHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatSeenHint.Text = "Since Monday";
            lblStatSeenHint.Name = "lblStatSeenHint";
            lblStatSeenHint.TabIndex = 17;
            //
            // tileFree
            //
            tileFree.Dock = DockStyle.Fill;
            tileFree.BackColor = Color.Transparent;
            tileFree.Margin = new Padding(0, 0, 4, 0);
            tileFree.Padding = new Padding(20, 12, 14, 16);
            tileFree.Controls.Add(lblStatFree);
            tileFree.Controls.Add(lblStatFreeCaption);
            tileFree.Controls.Add(lblStatFreeHint);
            tileFree.Name = "tileFree";
            tileFree.TabIndex = 18;
            //
            // lblStatFree
            //
            lblStatFree.BackColor = Color.Transparent;
            lblStatFree.Dock = DockStyle.Fill;
            lblStatFree.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatFree.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatFree.Text = "4";
            lblStatFree.TextAlign = ContentAlignment.MiddleLeft;
            lblStatFree.Name = "lblStatFree";
            lblStatFree.TabIndex = 19;
            //
            // lblStatFreeCaption
            //
            lblStatFreeCaption.Dock = DockStyle.Top;
            lblStatFreeCaption.BackColor = Color.Transparent;
            lblStatFreeCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatFreeCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatFreeCaption.Size = new Size(100, 20);
            lblStatFreeCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatFreeCaption.Text = "FREE SLOTS";
            lblStatFreeCaption.Name = "lblStatFreeCaption";
            lblStatFreeCaption.TabIndex = 20;
            //
            // lblStatFreeHint
            //
            lblStatFreeHint.Dock = DockStyle.Bottom;
            lblStatFreeHint.BackColor = Color.Transparent;
            lblStatFreeHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatFreeHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatFreeHint.Size = new Size(100, 20);
            lblStatFreeHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatFreeHint.Text = "Open today";
            lblStatFreeHint.Name = "lblStatFreeHint";
            lblStatFreeHint.TabIndex = 21;
            //
            // identityBlockHome
            //
            identityBlockHome.Dock = DockStyle.Fill;
            identityBlockHome.Margin = new Padding(0, 8, 0, 0);
            identityBlockHome.Size = new Size(980, 190);
            identityBlockHome.Name = "identityBlockHome";
            identityBlockHome.TabIndex = 22;
            //
            // tblSections
            //
            tblSections.Dock = DockStyle.Fill;
            tblSections.BackColor = Color.Transparent;
            tblSections.Margin = new Padding(0, 4, 0, 0);
            tblSections.ColumnCount = 2;
            tblSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSections.RowCount = 1;
            tblSections.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSections.Controls.Add(pnlApptSection, 0, 0);
            tblSections.Controls.Add(pnlRecordsSection, 1, 0);
            tblSections.Name = "tblSections";
            tblSections.TabIndex = 23;
            //
            // pnlApptSection
            //
            pnlApptSection.Dock = DockStyle.Fill;
            pnlApptSection.BackColor = Color.Transparent;
            pnlApptSection.Margin = new Padding(0, 0, 8, 0);
            pnlApptSection.ColumnCount = 1;
            pnlApptSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlApptSection.RowCount = 2;
            pnlApptSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pnlApptSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlApptSection.Controls.Add(lblAppointmentsCaption, 0, 0);
            pnlApptSection.Controls.Add(flowAppointments, 0, 1);
            pnlApptSection.Name = "pnlApptSection";
            pnlApptSection.TabIndex = 24;
            //
            // lblAppointmentsCaption
            //
            lblAppointmentsCaption.Anchor = AnchorStyles.Left;
            lblAppointmentsCaption.AutoSize = true;
            lblAppointmentsCaption.BackColor = Color.Transparent;
            lblAppointmentsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblAppointmentsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblAppointmentsCaption.Margin = new Padding(2, 0, 0, 8);
            lblAppointmentsCaption.Text = "Today's appointments";
            lblAppointmentsCaption.Name = "lblAppointmentsCaption";
            lblAppointmentsCaption.TabIndex = 25;
            //
            // flowAppointments
            //
            flowAppointments.Dock = DockStyle.Fill;
            flowAppointments.BackColor = Color.Transparent;
            flowAppointments.AutoScroll = true;
            flowAppointments.FlowDirection = FlowDirection.TopDown;
            flowAppointments.Margin = new Padding(0, 0, 0, 0);
            flowAppointments.WrapContents = false;
            flowAppointments.Controls.Add(appointmentCardSample1);
            flowAppointments.Controls.Add(appointmentCardSample2);
            flowAppointments.Name = "flowAppointments";
            flowAppointments.TabIndex = 26;
            //
            // appointmentCardSample1
            //
            appointmentCardSample1.Margin = new Padding(0, 0, 0, 4);
            appointmentCardSample1.Size = new Size(470, 180);
            appointmentCardSample1.Name = "appointmentCardSample1";
            appointmentCardSample1.TabIndex = 27;
            //
            // appointmentCardSample2
            //
            appointmentCardSample2.Margin = new Padding(0, 0, 0, 4);
            appointmentCardSample2.Size = new Size(470, 180);
            appointmentCardSample2.Name = "appointmentCardSample2";
            appointmentCardSample2.TabIndex = 28;
            //
            // pnlRecordsSection
            //
            pnlRecordsSection.Dock = DockStyle.Fill;
            pnlRecordsSection.BackColor = Color.Transparent;
            pnlRecordsSection.Margin = new Padding(8, 0, 0, 0);
            pnlRecordsSection.ColumnCount = 1;
            pnlRecordsSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlRecordsSection.RowCount = 2;
            pnlRecordsSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pnlRecordsSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlRecordsSection.Controls.Add(lblRecordsCaption, 0, 0);
            pnlRecordsSection.Controls.Add(flowRecords, 0, 1);
            pnlRecordsSection.Name = "pnlRecordsSection";
            pnlRecordsSection.TabIndex = 29;
            //
            // lblRecordsCaption
            //
            lblRecordsCaption.Anchor = AnchorStyles.Left;
            lblRecordsCaption.AutoSize = true;
            lblRecordsCaption.BackColor = Color.Transparent;
            lblRecordsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRecordsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRecordsCaption.Margin = new Padding(2, 0, 0, 8);
            lblRecordsCaption.Text = "Recent patient records";
            lblRecordsCaption.Name = "lblRecordsCaption";
            lblRecordsCaption.TabIndex = 30;
            //
            // flowRecords
            //
            flowRecords.Dock = DockStyle.Fill;
            flowRecords.BackColor = Color.Transparent;
            flowRecords.AutoScroll = true;
            flowRecords.FlowDirection = FlowDirection.TopDown;
            flowRecords.Margin = new Padding(0, 0, 0, 0);
            flowRecords.WrapContents = false;
            flowRecords.Controls.Add(recordCardSample1);
            flowRecords.Controls.Add(recordCardSample2);
            flowRecords.Controls.Add(noticeLetters);
            flowRecords.Name = "flowRecords";
            flowRecords.TabIndex = 31;
            //
            // recordCardSample1
            //
            recordCardSample1.Margin = new Padding(0, 0, 0, 4);
            recordCardSample1.Size = new Size(478, 132);
            recordCardSample1.Name = "recordCardSample1";
            recordCardSample1.TabIndex = 32;
            //
            // recordCardSample2
            //
            recordCardSample2.Margin = new Padding(0, 0, 0, 4);
            recordCardSample2.Size = new Size(478, 132);
            recordCardSample2.Name = "recordCardSample2";
            recordCardSample2.TabIndex = 33;
            //
            // noticeLetters
            //
            noticeLetters.IconGlyph = "";
            noticeLetters.Message = "Two referral letters are waiting for your signature.";
            noticeLetters.Margin = new Padding(0, 6, 0, 0);
            noticeLetters.Size = new Size(478, 86);
            noticeLetters.Name = "noticeLetters";
            noticeLetters.TabIndex = 42;
            //
            // DoctorHomeView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "DoctorHomeView";
            tblRoot.ResumeLayout(false);
            pnlHomeHeader.ResumeLayout(false);
            flowHomeHeader.ResumeLayout(false);
            tblStats.ResumeLayout(false);
            tileToday.ResumeLayout(false);
            tileRecords.ResumeLayout(false);
            tileSeen.ResumeLayout(false);
            tileFree.ResumeLayout(false);
            tblSections.ResumeLayout(false);
            pnlApptSection.ResumeLayout(false);
            flowAppointments.ResumeLayout(false);
            pnlRecordsSection.ResumeLayout(false);
            flowRecords.ResumeLayout(false);
            tblRoot.PerformLayout();
            pnlHomeHeader.PerformLayout();
            flowHomeHeader.PerformLayout();
            tblStats.PerformLayout();
            tileToday.PerformLayout();
            tileRecords.PerformLayout();
            tileSeen.PerformLayout();
            tileFree.PerformLayout();
            tblSections.PerformLayout();
            pnlApptSection.PerformLayout();
            flowAppointments.PerformLayout();
            pnlRecordsSection.PerformLayout();
            flowRecords.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private Panel pnlHomeHeader;
        private FlowLayoutPanel flowHomeHeader;
        private Label lblHomeHeader;
        private Label lblHomeSub;
        private TableLayoutPanel tblStats;
        private CardPanel tileToday;
        private Label lblStatToday;
        private Label lblStatTodayCaption;
        private Label lblStatTodayHint;
        private CardPanel tileRecords;
        private Label lblStatRecords;
        private Label lblStatRecordsCaption;
        private Label lblStatRecordsHint;
        private CardPanel tileSeen;
        private Label lblStatSeen;
        private Label lblStatSeenCaption;
        private Label lblStatSeenHint;
        private CardPanel tileFree;
        private Label lblStatFree;
        private Label lblStatFreeCaption;
        private Label lblStatFreeHint;
        private IdentityBlockView identityBlockHome;
        private TableLayoutPanel tblSections;
        private TableLayoutPanel pnlApptSection;
        private Label lblAppointmentsCaption;
        private FlowLayoutPanel flowAppointments;
        private AppointmentCardView appointmentCardSample1;
        private AppointmentCardView appointmentCardSample2;
        private TableLayoutPanel pnlRecordsSection;
        private Label lblRecordsCaption;
        private FlowLayoutPanel flowRecords;
        private RecordCardView recordCardSample1;
        private RecordCardView recordCardSample2;
        private NoticeCard noticeLetters;
    }
}
