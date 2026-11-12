namespace Haimen_Hospital_System
{
    partial class PatientHomeView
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
            noticeReminder = new NoticeCard();
            recordCard3 = new RecordCardView();
            tblTop = new TableLayoutPanel();
            panel2 = new CardPanel();
            tblStats = new TableLayoutPanel();
            tileUpcoming = new CardPanel();
            lblStatUpcomingCaption = new Label();
            lblStatUpcoming = new Label();
            tileRecords = new CardPanel();
            lblStatRecordsCaption = new Label();
            lblStatRecords = new Label();
            tileDays = new CardPanel();
            lblStatDaysCaption = new Label();
            lblStatDays = new Label();
            chipProfile = new ChipLabel();
            lblProfileName = new Label();
            picuimg = new RoundPicture();
            cardInfo = new CardPanel();
            tblInfo = new TableLayoutPanel();
            pnlEthnicityCaption = new Panel();
            lblethn = new Label();
            label9 = new Label();
            pnlEmailCaption = new Panel();
            lblmail = new Label();
            label3 = new Label();
            pnlBirthdayCaption = new Panel();
            lblbday = new Label();
            label6 = new Label();
            pnlAgeCaption = new Panel();
            lblage = new Label();
            label2 = new Label();
            pnlGenderCaption = new Panel();
            lblgndr = new Label();
            label10 = new Label();
            pnlNameCaption = new Panel();
            lblname = new Label();
            label11 = new Label();
            pnlNationalIdCaption = new Panel();
            lblnid = new Label();
            label5 = new Label();
            pnlUserIdCaption = new Panel();
            lbluid = new Label();
            label8 = new Label();
            btnRequestUpdate = new ModernButton();
            label1 = new Label();
            tblSections = new TableLayoutPanel();
            pnlApptSection = new Panel();
            pnlAppointments = new FlowLayoutPanel();
            appointmentCard1 = new AppointmentCardView();
            appointmentCard2 = new AppointmentCardView();
            pnlApptHeader = new Panel();
            btnBookAppointment = new ModernButton();
            lblAppointmentsCaption = new Label();
            pnlRecordsSection = new Panel();
            pnlRecords = new FlowLayoutPanel();
            recordCard1 = new RecordCardView();
            recordCard2 = new RecordCardView();
            pnlRecordsHeader = new Panel();
            btnViewAllRecords = new ModernButton();
            lblRecordsCaption = new Label();
            tblRoot.SuspendLayout();
            tblTop.SuspendLayout();
            panel2.SuspendLayout();
            tblStats.SuspendLayout();
            tileUpcoming.SuspendLayout();
            tileRecords.SuspendLayout();
            tileDays.SuspendLayout();
            cardInfo.SuspendLayout();
            tblInfo.SuspendLayout();
            pnlEthnicityCaption.SuspendLayout();
            pnlEmailCaption.SuspendLayout();
            pnlBirthdayCaption.SuspendLayout();
            pnlAgeCaption.SuspendLayout();
            pnlGenderCaption.SuspendLayout();
            pnlNameCaption.SuspendLayout();
            pnlNationalIdCaption.SuspendLayout();
            pnlUserIdCaption.SuspendLayout();
            tblSections.SuspendLayout();
            pnlApptSection.SuspendLayout();
            pnlAppointments.SuspendLayout();
            pnlApptHeader.SuspendLayout();
            pnlRecordsSection.SuspendLayout();
            pnlRecords.SuspendLayout();
            pnlRecordsHeader.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(tblTop, 0, 0);
            tblRoot.Controls.Add(tblSections, 0, 1);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 2;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 196F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Size = new Size(980, 706);
            tblRoot.TabIndex = 0;
            //
            // tblTop
            //
            tblTop.ColumnCount = 2;
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTop.Controls.Add(panel2, 0, 0);
            tblTop.Controls.Add(cardInfo, 1, 0);
            tblTop.Dock = DockStyle.Fill;
            tblTop.Location = new Point(0, 0);
            tblTop.Margin = new Padding(0);
            tblTop.Name = "tblTop";
            tblTop.RowCount = 1;
            tblTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTop.Size = new Size(980, 196);
            tblTop.TabIndex = 0;
            //
            // panel2
            //
            panel2.BackColor = Color.White;
            panel2.Controls.Add(tblStats);
            panel2.Controls.Add(chipProfile);
            panel2.Controls.Add(lblProfileName);
            panel2.Controls.Add(picuimg);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 196);
            panel2.TabIndex = 0;
            //
            // tblStats
            //
            tblStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblStats.BackColor = Color.Transparent;
            tblStats.ColumnCount = 3;
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblStats.Controls.Add(tileUpcoming, 0, 0);
            tblStats.Controls.Add(tileRecords, 1, 0);
            tblStats.Controls.Add(tileDays, 2, 0);
            tblStats.Location = new Point(22, 94);
            tblStats.Margin = new Padding(0);
            tblStats.Name = "tblStats";
            tblStats.RowCount = 1;
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblStats.Size = new Size(256, 76);
            tblStats.TabIndex = 3;
            //
            // tileUpcoming
            //
            tileUpcoming.BackColor = Color.Transparent;
            tileUpcoming.BorderColor = Color.FromArgb(250, 247, 242);
            tileUpcoming.CardColor = Color.FromArgb(250, 247, 242);
            tileUpcoming.Controls.Add(lblStatUpcomingCaption);
            tileUpcoming.Controls.Add(lblStatUpcoming);
            tileUpcoming.Dock = DockStyle.Fill;
            tileUpcoming.Location = new Point(0, 0);
            tileUpcoming.Margin = new Padding(0, 0, 8, 0);
            tileUpcoming.Name = "tileUpcoming";
            tileUpcoming.Padding = new Padding(10, 6, 6, 6);
            tileUpcoming.Radius = 11;
            tileUpcoming.Shadow = false;
            tileUpcoming.Size = new Size(77, 76);
            tileUpcoming.TabIndex = 0;
            //
            // lblStatUpcomingCaption
            //
            lblStatUpcomingCaption.BackColor = Color.Transparent;
            lblStatUpcomingCaption.Font = new Font("Segoe UI Variable Text", 8.25F);
            lblStatUpcomingCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatUpcomingCaption.Location = new Point(10, 36);
            lblStatUpcomingCaption.Name = "lblStatUpcomingCaption";
            lblStatUpcomingCaption.Size = new Size(64, 32);
            lblStatUpcomingCaption.TabIndex = 1;
            lblStatUpcomingCaption.Text = "Upcoming visits";
            //
            // lblStatUpcoming
            //
            lblStatUpcoming.AutoSize = true;
            lblStatUpcoming.BackColor = Color.Transparent;
            lblStatUpcoming.Font = new Font("Segoe UI Variable Display", 15.75F, FontStyle.Bold);
            lblStatUpcoming.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatUpcoming.Location = new Point(8, 5);
            lblStatUpcoming.Name = "lblStatUpcoming";
            lblStatUpcoming.Size = new Size(20, 30);
            lblStatUpcoming.TabIndex = 0;
            lblStatUpcoming.Text = "2";
            //
            // tileRecords
            //
            tileRecords.BackColor = Color.Transparent;
            tileRecords.BorderColor = Color.FromArgb(250, 247, 242);
            tileRecords.CardColor = Color.FromArgb(250, 247, 242);
            tileRecords.Controls.Add(lblStatRecordsCaption);
            tileRecords.Controls.Add(lblStatRecords);
            tileRecords.Dock = DockStyle.Fill;
            tileRecords.Location = new Point(85, 0);
            tileRecords.Margin = new Padding(0, 0, 8, 0);
            tileRecords.Name = "tileRecords";
            tileRecords.Padding = new Padding(10, 6, 6, 6);
            tileRecords.Radius = 11;
            tileRecords.Shadow = false;
            tileRecords.Size = new Size(77, 76);
            tileRecords.TabIndex = 1;
            //
            // lblStatRecordsCaption
            //
            lblStatRecordsCaption.BackColor = Color.Transparent;
            lblStatRecordsCaption.Font = new Font("Segoe UI Variable Text", 8.25F);
            lblStatRecordsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRecordsCaption.Location = new Point(10, 36);
            lblStatRecordsCaption.Name = "lblStatRecordsCaption";
            lblStatRecordsCaption.Size = new Size(64, 32);
            lblStatRecordsCaption.TabIndex = 1;
            lblStatRecordsCaption.Text = "Medical records";
            //
            // lblStatRecords
            //
            lblStatRecords.AutoSize = true;
            lblStatRecords.BackColor = Color.Transparent;
            lblStatRecords.Font = new Font("Segoe UI Variable Display", 15.75F, FontStyle.Bold);
            lblStatRecords.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatRecords.Location = new Point(8, 5);
            lblStatRecords.Name = "lblStatRecords";
            lblStatRecords.Size = new Size(20, 30);
            lblStatRecords.TabIndex = 0;
            lblStatRecords.Text = "2";
            //
            // tileDays
            //
            tileDays.BackColor = Color.Transparent;
            tileDays.BorderColor = Color.FromArgb(250, 247, 242);
            tileDays.CardColor = Color.FromArgb(250, 247, 242);
            tileDays.Controls.Add(lblStatDaysCaption);
            tileDays.Controls.Add(lblStatDays);
            tileDays.Dock = DockStyle.Fill;
            tileDays.Location = new Point(170, 0);
            tileDays.Margin = new Padding(0);
            tileDays.Name = "tileDays";
            tileDays.Padding = new Padding(10, 6, 6, 6);
            tileDays.Radius = 11;
            tileDays.Shadow = false;
            tileDays.Size = new Size(86, 76);
            tileDays.TabIndex = 2;
            //
            // lblStatDaysCaption
            //
            lblStatDaysCaption.BackColor = Color.Transparent;
            lblStatDaysCaption.Font = new Font("Segoe UI Variable Text", 8.25F);
            lblStatDaysCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatDaysCaption.Location = new Point(10, 36);
            lblStatDaysCaption.Name = "lblStatDaysCaption";
            lblStatDaysCaption.Size = new Size(72, 32);
            lblStatDaysCaption.TabIndex = 1;
            lblStatDaysCaption.Text = "Days to next visit";
            //
            // lblStatDays
            //
            lblStatDays.AutoSize = true;
            lblStatDays.BackColor = Color.Transparent;
            lblStatDays.Font = new Font("Segoe UI Variable Display", 15.75F, FontStyle.Bold);
            lblStatDays.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatDays.Location = new Point(8, 5);
            lblStatDays.Name = "lblStatDays";
            lblStatDays.Size = new Size(20, 30);
            lblStatDays.TabIndex = 0;
            lblStatDays.Text = "3";
            //
            // chipProfile
            //
            chipProfile.AutoSize = true;
            chipProfile.BackColor = Color.Transparent;
            chipProfile.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            chipProfile.Location = new Point(92, 56);
            chipProfile.Name = "chipProfile";
            chipProfile.Size = new Size(116, 25);
            chipProfile.TabIndex = 2;
            chipProfile.Text = "Active patient";
            //
            // lblProfileName
            //
            lblProfileName.AutoEllipsis = true;
            lblProfileName.BackColor = Color.Transparent;
            lblProfileName.Font = new Font("Segoe UI Variable Display", 12.75F, FontStyle.Bold);
            lblProfileName.ForeColor = Color.FromArgb(43, 45, 66);
            lblProfileName.Location = new Point(92, 26);
            lblProfileName.Name = "lblProfileName";
            lblProfileName.Size = new Size(190, 26);
            lblProfileName.TabIndex = 1;
            lblProfileName.Text = "Priya Nair";
            //
            // picuimg
            //
            picuimg.BackColor = Color.Transparent;
            picuimg.Location = new Point(24, 22);
            picuimg.Name = "picuimg";
            picuimg.Size = new Size(58, 58);
            picuimg.TabIndex = 0;
            picuimg.TabStop = false;
            //
            // cardInfo
            //
            cardInfo.BackColor = Color.White;
            cardInfo.Controls.Add(tblInfo);
            cardInfo.Controls.Add(btnRequestUpdate);
            cardInfo.Controls.Add(label1);
            cardInfo.Dock = DockStyle.Fill;
            cardInfo.Location = new Point(300, 0);
            cardInfo.Margin = new Padding(0);
            cardInfo.Name = "cardInfo";
            cardInfo.Size = new Size(680, 196);
            cardInfo.TabIndex = 1;
            //
            // tblInfo
            //
            tblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tblInfo.BackColor = Color.Transparent;
            tblInfo.ColumnCount = 4;
            tblInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tblInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblInfo.Controls.Add(pnlEthnicityCaption, 3, 1);
            tblInfo.Controls.Add(pnlEmailCaption, 2, 1);
            tblInfo.Controls.Add(pnlBirthdayCaption, 1, 1);
            tblInfo.Controls.Add(pnlAgeCaption, 0, 1);
            tblInfo.Controls.Add(pnlGenderCaption, 3, 0);
            tblInfo.Controls.Add(pnlNameCaption, 2, 0);
            tblInfo.Controls.Add(pnlNationalIdCaption, 1, 0);
            tblInfo.Controls.Add(pnlUserIdCaption, 0, 0);
            tblInfo.Location = new Point(22, 62);
            tblInfo.Margin = new Padding(0);
            tblInfo.Name = "tblInfo";
            tblInfo.RowCount = 2;
            tblInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblInfo.Size = new Size(636, 108);
            tblInfo.TabIndex = 2;
            //
            // pnlEthnicityCaption
            //
            pnlEthnicityCaption.BackColor = Color.Transparent;
            pnlEthnicityCaption.Controls.Add(lblethn);
            pnlEthnicityCaption.Controls.Add(label9);
            pnlEthnicityCaption.Dock = DockStyle.Fill;
            pnlEthnicityCaption.Location = new Point(496, 54);
            pnlEthnicityCaption.Margin = new Padding(0);
            pnlEthnicityCaption.Name = "pnlEthnicityCaption";
            pnlEthnicityCaption.Size = new Size(140, 54);
            pnlEthnicityCaption.TabIndex = 7;
            //
            // lblethn
            //
            lblethn.AutoEllipsis = true;
            lblethn.BackColor = Color.Transparent;
            lblethn.Dock = DockStyle.Fill;
            lblethn.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblethn.ForeColor = Color.FromArgb(43, 45, 66);
            lblethn.Location = new Point(0, 18);
            lblethn.Name = "lblethn";
            lblethn.Size = new Size(140, 36);
            lblethn.TabIndex = 1;
            lblethn.Text = "Not stated";
            //
            // label9
            //
            label9.BackColor = Color.Transparent;
            label9.Dock = DockStyle.Top;
            label9.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(102, 106, 126);
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(140, 18);
            label9.TabIndex = 0;
            label9.Text = "ETHNICITY";
            //
            // pnlEmailCaption
            //
            pnlEmailCaption.BackColor = Color.Transparent;
            pnlEmailCaption.Controls.Add(lblmail);
            pnlEmailCaption.Controls.Add(label3);
            pnlEmailCaption.Dock = DockStyle.Fill;
            pnlEmailCaption.Location = new Point(305, 54);
            pnlEmailCaption.Margin = new Padding(0);
            pnlEmailCaption.Name = "pnlEmailCaption";
            pnlEmailCaption.Size = new Size(191, 54);
            pnlEmailCaption.TabIndex = 6;
            //
            // lblmail
            //
            lblmail.AutoEllipsis = true;
            lblmail.BackColor = Color.Transparent;
            lblmail.Dock = DockStyle.Fill;
            lblmail.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblmail.ForeColor = Color.FromArgb(43, 45, 66);
            lblmail.Location = new Point(0, 18);
            lblmail.Name = "lblmail";
            lblmail.Size = new Size(191, 36);
            lblmail.TabIndex = 1;
            lblmail.Text = "priya.nair@example.com";
            //
            // label3
            //
            label3.BackColor = Color.Transparent;
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(102, 106, 126);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(191, 18);
            label3.TabIndex = 0;
            label3.Text = "EMAIL";
            //
            // pnlBirthdayCaption
            //
            pnlBirthdayCaption.BackColor = Color.Transparent;
            pnlBirthdayCaption.Controls.Add(lblbday);
            pnlBirthdayCaption.Controls.Add(label6);
            pnlBirthdayCaption.Dock = DockStyle.Fill;
            pnlBirthdayCaption.Location = new Point(139, 54);
            pnlBirthdayCaption.Margin = new Padding(0);
            pnlBirthdayCaption.Name = "pnlBirthdayCaption";
            pnlBirthdayCaption.Size = new Size(166, 54);
            pnlBirthdayCaption.TabIndex = 5;
            //
            // lblbday
            //
            lblbday.AutoEllipsis = true;
            lblbday.BackColor = Color.Transparent;
            lblbday.Dock = DockStyle.Fill;
            lblbday.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblbday.ForeColor = Color.FromArgb(43, 45, 66);
            lblbday.Location = new Point(0, 18);
            lblbday.Name = "lblbday";
            lblbday.Size = new Size(166, 36);
            lblbday.TabIndex = 1;
            lblbday.Text = "12 Apr 1999";
            //
            // label6
            //
            label6.BackColor = Color.Transparent;
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(102, 106, 126);
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(166, 18);
            label6.TabIndex = 0;
            label6.Text = "BIRTHDAY";
            //
            // pnlAgeCaption
            //
            pnlAgeCaption.BackColor = Color.Transparent;
            pnlAgeCaption.Controls.Add(lblage);
            pnlAgeCaption.Controls.Add(label2);
            pnlAgeCaption.Dock = DockStyle.Fill;
            pnlAgeCaption.Location = new Point(0, 54);
            pnlAgeCaption.Margin = new Padding(0);
            pnlAgeCaption.Name = "pnlAgeCaption";
            pnlAgeCaption.Size = new Size(139, 54);
            pnlAgeCaption.TabIndex = 4;
            //
            // lblage
            //
            lblage.AutoEllipsis = true;
            lblage.BackColor = Color.Transparent;
            lblage.Dock = DockStyle.Fill;
            lblage.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblage.ForeColor = Color.FromArgb(43, 45, 66);
            lblage.Location = new Point(0, 18);
            lblage.Name = "lblage";
            lblage.Size = new Size(139, 36);
            lblage.TabIndex = 1;
            lblage.Text = "27";
            //
            // label2
            //
            label2.BackColor = Color.Transparent;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(102, 106, 126);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(139, 18);
            label2.TabIndex = 0;
            label2.Text = "AGE";
            //
            // pnlGenderCaption
            //
            pnlGenderCaption.BackColor = Color.Transparent;
            pnlGenderCaption.Controls.Add(lblgndr);
            pnlGenderCaption.Controls.Add(label10);
            pnlGenderCaption.Dock = DockStyle.Fill;
            pnlGenderCaption.Location = new Point(496, 0);
            pnlGenderCaption.Margin = new Padding(0);
            pnlGenderCaption.Name = "pnlGenderCaption";
            pnlGenderCaption.Size = new Size(140, 54);
            pnlGenderCaption.TabIndex = 3;
            //
            // lblgndr
            //
            lblgndr.AutoEllipsis = true;
            lblgndr.BackColor = Color.Transparent;
            lblgndr.Dock = DockStyle.Fill;
            lblgndr.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblgndr.ForeColor = Color.FromArgb(43, 45, 66);
            lblgndr.Location = new Point(0, 18);
            lblgndr.Name = "lblgndr";
            lblgndr.Size = new Size(140, 36);
            lblgndr.TabIndex = 1;
            lblgndr.Text = "Female";
            //
            // label10
            //
            label10.BackColor = Color.Transparent;
            label10.Dock = DockStyle.Top;
            label10.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(102, 106, 126);
            label10.Location = new Point(0, 0);
            label10.Name = "label10";
            label10.Size = new Size(140, 18);
            label10.TabIndex = 0;
            label10.Text = "GENDER";
            //
            // pnlNameCaption
            //
            pnlNameCaption.BackColor = Color.Transparent;
            pnlNameCaption.Controls.Add(lblname);
            pnlNameCaption.Controls.Add(label11);
            pnlNameCaption.Dock = DockStyle.Fill;
            pnlNameCaption.Location = new Point(305, 0);
            pnlNameCaption.Margin = new Padding(0);
            pnlNameCaption.Name = "pnlNameCaption";
            pnlNameCaption.Size = new Size(191, 54);
            pnlNameCaption.TabIndex = 2;
            //
            // lblname
            //
            lblname.AutoEllipsis = true;
            lblname.BackColor = Color.Transparent;
            lblname.Dock = DockStyle.Fill;
            lblname.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblname.ForeColor = Color.FromArgb(43, 45, 66);
            lblname.Location = new Point(0, 18);
            lblname.Name = "lblname";
            lblname.Size = new Size(191, 36);
            lblname.TabIndex = 1;
            lblname.Text = "Priya Nair";
            //
            // label11
            //
            label11.BackColor = Color.Transparent;
            label11.Dock = DockStyle.Top;
            label11.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(102, 106, 126);
            label11.Location = new Point(0, 0);
            label11.Name = "label11";
            label11.Size = new Size(191, 18);
            label11.TabIndex = 0;
            label11.Text = "NAME";
            //
            // pnlNationalIdCaption
            //
            pnlNationalIdCaption.BackColor = Color.Transparent;
            pnlNationalIdCaption.Controls.Add(lblnid);
            pnlNationalIdCaption.Controls.Add(label5);
            pnlNationalIdCaption.Dock = DockStyle.Fill;
            pnlNationalIdCaption.Location = new Point(139, 0);
            pnlNationalIdCaption.Margin = new Padding(0);
            pnlNationalIdCaption.Name = "pnlNationalIdCaption";
            pnlNationalIdCaption.Size = new Size(166, 54);
            pnlNationalIdCaption.TabIndex = 1;
            //
            // lblnid
            //
            lblnid.AutoEllipsis = true;
            lblnid.BackColor = Color.Transparent;
            lblnid.Dock = DockStyle.Fill;
            lblnid.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblnid.ForeColor = Color.FromArgb(43, 45, 66);
            lblnid.Location = new Point(0, 18);
            lblnid.Name = "lblnid";
            lblnid.Size = new Size(166, 36);
            lblnid.TabIndex = 1;
            lblnid.Text = "1999-0412-7731";
            //
            // label5
            //
            label5.BackColor = Color.Transparent;
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(102, 106, 126);
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(166, 18);
            label5.TabIndex = 0;
            label5.Text = "NATIONAL ID";
            //
            // pnlUserIdCaption
            //
            pnlUserIdCaption.BackColor = Color.Transparent;
            pnlUserIdCaption.Controls.Add(lbluid);
            pnlUserIdCaption.Controls.Add(label8);
            pnlUserIdCaption.Dock = DockStyle.Fill;
            pnlUserIdCaption.Location = new Point(0, 0);
            pnlUserIdCaption.Margin = new Padding(0);
            pnlUserIdCaption.Name = "pnlUserIdCaption";
            pnlUserIdCaption.Size = new Size(139, 54);
            pnlUserIdCaption.TabIndex = 0;
            //
            // lbluid
            //
            lbluid.AutoEllipsis = true;
            lbluid.BackColor = Color.Transparent;
            lbluid.Dock = DockStyle.Fill;
            lbluid.Font = new Font("Segoe UI Variable Text", 10.5F);
            lbluid.ForeColor = Color.FromArgb(43, 45, 66);
            lbluid.Location = new Point(0, 18);
            lbluid.Name = "lbluid";
            lbluid.Size = new Size(139, 36);
            lbluid.TabIndex = 1;
            lbluid.Text = "HMN-20418";
            //
            // label8
            //
            label8.BackColor = Color.Transparent;
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(102, 106, 126);
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(139, 18);
            label8.TabIndex = 0;
            label8.Text = "USER ID";
            //
            // btnRequestUpdate
            //
            btnRequestUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRequestUpdate.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btnRequestUpdate.Location = new Point(510, 16);
            btnRequestUpdate.Name = "btnRequestUpdate";
            btnRequestUpdate.Radius = 15;
            btnRequestUpdate.Size = new Size(148, 32);
            btnRequestUpdate.TabIndex = 1;
            btnRequestUpdate.Text = "Request update";
            btnRequestUpdate.Variant = ButtonVariant.Soft;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(43, 45, 66);
            label1.Location = new Point(22, 20);
            label1.Name = "label1";
            label1.Size = new Size(120, 21);
            label1.TabIndex = 0;
            label1.Text = "User information";
            //
            // tblSections
            //
            tblSections.ColumnCount = 2;
            tblSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSections.Controls.Add(pnlApptSection, 0, 0);
            tblSections.Controls.Add(pnlRecordsSection, 1, 0);
            tblSections.Dock = DockStyle.Fill;
            tblSections.Location = new Point(0, 196);
            tblSections.Margin = new Padding(0);
            tblSections.Name = "tblSections";
            tblSections.RowCount = 1;
            tblSections.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSections.Size = new Size(980, 510);
            tblSections.TabIndex = 1;
            //
            // pnlApptSection
            //
            pnlApptSection.Controls.Add(pnlAppointments);
            pnlApptSection.Controls.Add(pnlApptHeader);
            pnlApptSection.Dock = DockStyle.Fill;
            pnlApptSection.Location = new Point(0, 0);
            pnlApptSection.Margin = new Padding(0, 0, 8, 0);
            pnlApptSection.Name = "pnlApptSection";
            pnlApptSection.Size = new Size(482, 510);
            pnlApptSection.TabIndex = 0;
            //
            // pnlAppointments
            //
            pnlAppointments.AutoScroll = true;
            pnlAppointments.Controls.Add(appointmentCard1);
            pnlAppointments.Controls.Add(appointmentCard2);
            pnlAppointments.Controls.Add(noticeReminder);
            pnlAppointments.Dock = DockStyle.Fill;
            pnlAppointments.FlowDirection = FlowDirection.TopDown;
            pnlAppointments.Location = new Point(0, 44);
            pnlAppointments.Margin = new Padding(0);
            pnlAppointments.Name = "pnlAppointments";
            pnlAppointments.Size = new Size(482, 466);
            pnlAppointments.TabIndex = 1;
            pnlAppointments.WrapContents = false;
            //
            // appointmentCard1
            //
            appointmentCard1.Location = new Point(0, 0);
            appointmentCard1.Margin = new Padding(0, 0, 0, 2);
            appointmentCard1.Name = "appointmentCard1";
            appointmentCard1.Size = new Size(470, 180);
            appointmentCard1.TabIndex = 0;
            //
            // appointmentCard2
            //
            appointmentCard2.Location = new Point(0, 182);
            appointmentCard2.Margin = new Padding(0, 0, 0, 2);
            appointmentCard2.Name = "appointmentCard2";
            appointmentCard2.Size = new Size(470, 180);
            appointmentCard2.TabIndex = 1;
            //
            // pnlApptHeader
            //
            pnlApptHeader.Controls.Add(btnBookAppointment);
            pnlApptHeader.Controls.Add(lblAppointmentsCaption);
            pnlApptHeader.Dock = DockStyle.Top;
            pnlApptHeader.Location = new Point(0, 0);
            pnlApptHeader.Name = "pnlApptHeader";
            pnlApptHeader.Size = new Size(482, 44);
            pnlApptHeader.TabIndex = 0;
            //
            // btnBookAppointment
            //
            btnBookAppointment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBookAppointment.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btnBookAppointment.Location = new Point(384, 6);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Radius = 15;
            btnBookAppointment.Size = new Size(84, 32);
            btnBookAppointment.TabIndex = 1;
            btnBookAppointment.Text = "Book";
            btnBookAppointment.Variant = ButtonVariant.Soft;
            //
            // lblAppointmentsCaption
            //
            lblAppointmentsCaption.AutoSize = true;
            lblAppointmentsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblAppointmentsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblAppointmentsCaption.Location = new Point(8, 11);
            lblAppointmentsCaption.Name = "lblAppointmentsCaption";
            lblAppointmentsCaption.Size = new Size(120, 21);
            lblAppointmentsCaption.TabIndex = 0;
            lblAppointmentsCaption.Text = "My Appointments";
            //
            // pnlRecordsSection
            //
            pnlRecordsSection.Controls.Add(pnlRecords);
            pnlRecordsSection.Controls.Add(pnlRecordsHeader);
            pnlRecordsSection.Dock = DockStyle.Fill;
            pnlRecordsSection.Location = new Point(490, 0);
            pnlRecordsSection.Margin = new Padding(8, 0, 0, 0);
            pnlRecordsSection.Name = "pnlRecordsSection";
            pnlRecordsSection.Size = new Size(490, 510);
            pnlRecordsSection.TabIndex = 1;
            //
            // pnlRecords
            //
            pnlRecords.AutoScroll = true;
            pnlRecords.Controls.Add(recordCard1);
            pnlRecords.Controls.Add(recordCard2);
            pnlRecords.Controls.Add(recordCard3);
            pnlRecords.Dock = DockStyle.Fill;
            pnlRecords.FlowDirection = FlowDirection.TopDown;
            pnlRecords.Location = new Point(0, 44);
            pnlRecords.Margin = new Padding(0);
            pnlRecords.Name = "pnlRecords";
            pnlRecords.Size = new Size(490, 466);
            pnlRecords.TabIndex = 1;
            pnlRecords.WrapContents = false;
            //
            // recordCard1
            //
            recordCard1.Location = new Point(0, 0);
            recordCard1.Margin = new Padding(0, 0, 0, 2);
            recordCard1.Name = "recordCard1";
            recordCard1.Size = new Size(478, 132);
            recordCard1.TabIndex = 0;
            //
            // recordCard2
            //
            recordCard2.Location = new Point(0, 134);
            recordCard2.Margin = new Padding(0, 0, 0, 2);
            recordCard2.Name = "recordCard2";
            recordCard2.Size = new Size(478, 132);
            recordCard2.TabIndex = 1;
            //
            // pnlRecordsHeader
            //
            pnlRecordsHeader.Controls.Add(btnViewAllRecords);
            pnlRecordsHeader.Controls.Add(lblRecordsCaption);
            pnlRecordsHeader.Dock = DockStyle.Top;
            pnlRecordsHeader.Location = new Point(0, 0);
            pnlRecordsHeader.Name = "pnlRecordsHeader";
            pnlRecordsHeader.Size = new Size(490, 44);
            pnlRecordsHeader.TabIndex = 0;
            //
            // btnViewAllRecords
            //
            btnViewAllRecords.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewAllRecords.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btnViewAllRecords.Location = new Point(372, 6);
            btnViewAllRecords.Name = "btnViewAllRecords";
            btnViewAllRecords.Radius = 15;
            btnViewAllRecords.Size = new Size(104, 32);
            btnViewAllRecords.TabIndex = 1;
            btnViewAllRecords.Text = "View all";
            btnViewAllRecords.Variant = ButtonVariant.Soft;
            //
            // lblRecordsCaption
            //
            lblRecordsCaption.AutoSize = true;
            lblRecordsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRecordsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRecordsCaption.Location = new Point(8, 11);
            lblRecordsCaption.Name = "lblRecordsCaption";
            lblRecordsCaption.Size = new Size(97, 21);
            lblRecordsCaption.TabIndex = 0;
            lblRecordsCaption.Text = "Your Records";
            //
            // recordCard3
            //
            recordCard3.Margin = new Padding(0, 0, 0, 2);
            recordCard3.Size = new Size(478, 132);
            recordCard3.Name = "recordCard3";
            recordCard3.TabIndex = 40;
            //
            // noticeReminder
            //
            noticeReminder.IconGlyph = "";
            noticeReminder.Message = "Please bring a photo ID and your insurance card to your next visit.";
            noticeReminder.Margin = new Padding(0, 6, 0, 0);
            noticeReminder.Size = new Size(470, 86);
            noticeReminder.Name = "noticeReminder";
            noticeReminder.TabIndex = 41;
            //
            // PatientHomeView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(tblRoot);
            Name = "PatientHomeView";
            Size = new Size(980, 706);
            tblRoot.ResumeLayout(false);
            tblTop.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tblStats.ResumeLayout(false);
            tileUpcoming.ResumeLayout(false);
            tileUpcoming.PerformLayout();
            tileRecords.ResumeLayout(false);
            tileRecords.PerformLayout();
            tileDays.ResumeLayout(false);
            tileDays.PerformLayout();
            cardInfo.ResumeLayout(false);
            cardInfo.PerformLayout();
            tblInfo.ResumeLayout(false);
            pnlEthnicityCaption.ResumeLayout(false);
            pnlEmailCaption.ResumeLayout(false);
            pnlBirthdayCaption.ResumeLayout(false);
            pnlAgeCaption.ResumeLayout(false);
            pnlGenderCaption.ResumeLayout(false);
            pnlNameCaption.ResumeLayout(false);
            pnlNationalIdCaption.ResumeLayout(false);
            pnlUserIdCaption.ResumeLayout(false);
            tblSections.ResumeLayout(false);
            pnlApptSection.ResumeLayout(false);
            pnlAppointments.ResumeLayout(false);
            pnlApptHeader.ResumeLayout(false);
            pnlApptHeader.PerformLayout();
            pnlRecordsSection.ResumeLayout(false);
            pnlRecords.ResumeLayout(false);
            pnlRecordsHeader.ResumeLayout(false);
            pnlRecordsHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblTop;
        private CardPanel panel2;
        private TableLayoutPanel tblStats;
        private CardPanel tileUpcoming;
        private Label lblStatUpcomingCaption;
        private Label lblStatUpcoming;
        private CardPanel tileRecords;
        private Label lblStatRecordsCaption;
        private Label lblStatRecords;
        private CardPanel tileDays;
        private Label lblStatDaysCaption;
        private Label lblStatDays;
        private ChipLabel chipProfile;
        private Label lblProfileName;
        private RoundPicture picuimg;
        private CardPanel cardInfo;
        private TableLayoutPanel tblInfo;
        private Panel pnlEthnicityCaption;
        private Label lblethn;
        private Label label9;
        private Panel pnlEmailCaption;
        private Label lblmail;
        private Label label3;
        private Panel pnlBirthdayCaption;
        private Label lblbday;
        private Label label6;
        private Panel pnlAgeCaption;
        private Label lblage;
        private Label label2;
        private Panel pnlGenderCaption;
        private Label lblgndr;
        private Label label10;
        private Panel pnlNameCaption;
        private Label lblname;
        private Label label11;
        private Panel pnlNationalIdCaption;
        private Label lblnid;
        private Label label5;
        private Panel pnlUserIdCaption;
        private Label lbluid;
        private Label label8;
        private ModernButton btnRequestUpdate;
        private Label label1;
        private TableLayoutPanel tblSections;
        private Panel pnlApptSection;
        private FlowLayoutPanel pnlAppointments;
        private AppointmentCardView appointmentCard1;
        private AppointmentCardView appointmentCard2;
        private Panel pnlApptHeader;
        private ModernButton btnBookAppointment;
        private Label lblAppointmentsCaption;
        private Panel pnlRecordsSection;
        private FlowLayoutPanel pnlRecords;
        private RecordCardView recordCard1;
        private RecordCardView recordCard2;
        private Panel pnlRecordsHeader;
        private ModernButton btnViewAllRecords;
        private Label lblRecordsCaption;
        private RecordCardView recordCard3;
        private NoticeCard noticeReminder;
    }
}
