namespace Haimen_Hospital_System
{
    partial class DoctorTimingsView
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
            ListViewItem listViewItem8 = new ListViewItem(new string[] { "Thursday 12 Nov", "09:00 - 16:00", "Clinic, R301", "Consultations" }, -1);
            ListViewItem listViewItem9 = new ListViewItem(new string[] { "Friday 13 Nov", "09:00 - 16:00", "Theatre 2", "Surgery list" }, -1);
            ListViewItem listViewItem10 = new ListViewItem(new string[] { "Saturday 14 Nov", "09:00 - 12:00", "Clinic, R301", "Walk-in clinic" }, -1);
            ListViewItem listViewItem11 = new ListViewItem(new string[] { "Sunday 15 Nov", "Day off", "", "Rest day" }, -1);
            ListViewItem listViewItem12 = new ListViewItem(new string[] { "Monday 16 Nov", "09:00 - 16:00", "Clinic, R301", "Consultations" }, -1);
            ListViewItem listViewItem13 = new ListViewItem(new string[] { "Tuesday 17 Nov", "09:00 - 16:00", "Theatre 2", "Surgery list" }, -1);
            ListViewItem listViewItem14 = new ListViewItem(new string[] { "Wednesday 18 Nov", "09:00 - 16:00", "Clinic, R301", "Follow-ups" }, -1);
            tblRoot = new TableLayoutPanel();
            tblHeader = new TableLayoutPanel();
            flowHeader = new FlowLayoutPanel();
            lblPageTitle = new Label();
            lblPageSub = new Label();
            pnldivider = new Panel();
            tblBody = new TableLayoutPanel();
            tblDoctorsCol = new TableLayoutPanel();
            lblCheckDocCaption = new Label();
            cardSearch = new CardPanel();
            tblSearch = new TableLayoutPanel();
            lblSearch = new Label();
            lblFilterBy = new Label();
            txtSearch = new RoundedInput();
            hostFilter = new CardPanel();
            cmbFilter = new ComboBox();
            flowDoctors = new FlowLayoutPanel();
            doctorCardSample1 = new DoctorCardView();
            doctorCardSample2 = new DoctorCardView();
            doctorCardSample3 = new DoctorCardView();
            doctorCardSample4 = new DoctorCardView();
            doctorCardSample5 = new DoctorCardView();
            tblTimetableCol = new TableLayoutPanel();
            cardTimetable = new CardPanel();
            availabilityPicker = new AvailabilityPickerView();
            cardWeek = new CardPanel();
            tblWeek = new TableLayoutPanel();
            lblWeekCaption = new Label();
            hostWeek = new CardPanel();
            lvWeek = new ListView();
            colWeekDay = new ColumnHeader();
            colWeekHours = new ColumnHeader();
            colWeekPlace = new ColumnHeader();
            colWeekNote = new ColumnHeader();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            tblBody.SuspendLayout();
            tblDoctorsCol.SuspendLayout();
            cardSearch.SuspendLayout();
            tblSearch.SuspendLayout();
            hostFilter.SuspendLayout();
            flowDoctors.SuspendLayout();
            tblTimetableCol.SuspendLayout();
            cardTimetable.SuspendLayout();
            cardWeek.SuspendLayout();
            tblWeek.SuspendLayout();
            hostWeek.SuspendLayout();
            SuspendLayout();
            // 
            // tblRoot
            // 
            tblRoot.BackColor = Color.Transparent;
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(tblBody, 0, 2);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 3;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Size = new Size(1324, 808);
            tblRoot.TabIndex = 0;
            // 
            // tblHeader
            // 
            tblHeader.BackColor = Color.Transparent;
            tblHeader.ColumnCount = 1;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.Controls.Add(flowHeader, 0, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(0, 0);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblHeader.Size = new Size(1324, 60);
            tblHeader.TabIndex = 1;
            // 
            // flowHeader
            // 
            flowHeader.BackColor = Color.Transparent;
            flowHeader.Controls.Add(lblPageTitle);
            flowHeader.Controls.Add(lblPageSub);
            flowHeader.Dock = DockStyle.Fill;
            flowHeader.FlowDirection = FlowDirection.TopDown;
            flowHeader.Location = new Point(0, 0);
            flowHeader.Margin = new Padding(0);
            flowHeader.Name = "flowHeader";
            flowHeader.Size = new Size(1324, 60);
            flowHeader.TabIndex = 2;
            flowHeader.WrapContents = false;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblPageTitle.Location = new Point(0, 0);
            lblPageTitle.Margin = new Padding(0, 0, 0, 2);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(186, 32);
            lblPageTitle.TabIndex = 3;
            lblPageTitle.Text = "Doctor timings";
            // 
            // lblPageSub
            // 
            lblPageSub.AutoSize = true;
            lblPageSub.BackColor = Color.Transparent;
            lblPageSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblPageSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblPageSub.Location = new Point(2, 34);
            lblPageSub.Margin = new Padding(2, 0, 0, 0);
            lblPageSub.Name = "lblPageSub";
            lblPageSub.Size = new Size(362, 19);
            lblPageSub.TabIndex = 4;
            lblPageSub.Text = "See which days each doctor is in, and their working hours.";
            // 
            // pnldivider
            // 
            pnldivider.BackColor = Color.FromArgb(236, 229, 220);
            pnldivider.Dock = DockStyle.Top;
            pnldivider.Location = new Point(0, 60);
            pnldivider.Margin = new Padding(0);
            pnldivider.Name = "pnldivider";
            pnldivider.Size = new Size(1324, 1);
            pnldivider.TabIndex = 5;
            // 
            // tblBody
            // 
            tblBody.BackColor = Color.Transparent;
            tblBody.ColumnCount = 2;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.Controls.Add(tblDoctorsCol, 0, 0);
            tblBody.Controls.Add(tblTimetableCol, 1, 0);
            tblBody.Dock = DockStyle.Fill;
            tblBody.Location = new Point(0, 73);
            tblBody.Margin = new Padding(0, 12, 0, 0);
            tblBody.Name = "tblBody";
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Size = new Size(1324, 735);
            tblBody.TabIndex = 6;
            // 
            // tblDoctorsCol
            // 
            tblDoctorsCol.BackColor = Color.Transparent;
            tblDoctorsCol.ColumnCount = 1;
            tblDoctorsCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDoctorsCol.Controls.Add(lblCheckDocCaption, 0, 0);
            tblDoctorsCol.Controls.Add(cardSearch, 0, 1);
            tblDoctorsCol.Controls.Add(flowDoctors, 0, 2);
            tblDoctorsCol.Dock = DockStyle.Fill;
            tblDoctorsCol.Location = new Point(0, 0);
            tblDoctorsCol.Margin = new Padding(0, 0, 8, 0);
            tblDoctorsCol.Name = "tblDoctorsCol";
            tblDoctorsCol.RowCount = 3;
            tblDoctorsCol.RowStyles.Add(new RowStyle());
            tblDoctorsCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tblDoctorsCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblDoctorsCol.Size = new Size(452, 735);
            tblDoctorsCol.TabIndex = 7;
            // 
            // lblCheckDocCaption
            // 
            lblCheckDocCaption.Anchor = AnchorStyles.Left;
            lblCheckDocCaption.AutoSize = true;
            lblCheckDocCaption.BackColor = Color.Transparent;
            lblCheckDocCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblCheckDocCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblCheckDocCaption.Location = new Point(2, 0);
            lblCheckDocCaption.Margin = new Padding(2, 0, 0, 8);
            lblCheckDocCaption.Name = "lblCheckDocCaption";
            lblCheckDocCaption.Size = new Size(224, 20);
            lblCheckDocCaption.TabIndex = 8;
            lblCheckDocCaption.Text = "Check our doctors' availability";
            // 
            // cardSearch
            // 
            cardSearch.BackColor = Color.Transparent;
            cardSearch.Controls.Add(tblSearch);
            cardSearch.Dock = DockStyle.Fill;
            cardSearch.Location = new Point(0, 28);
            cardSearch.Margin = new Padding(0);
            cardSearch.Name = "cardSearch";
            cardSearch.Padding = new Padding(14, 10, 12, 14);
            cardSearch.Size = new Size(452, 100);
            cardSearch.TabIndex = 9;
            // 
            // tblSearch
            // 
            tblSearch.BackColor = Color.Transparent;
            tblSearch.ColumnCount = 2;
            tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tblSearch.Controls.Add(lblSearch, 0, 0);
            tblSearch.Controls.Add(lblFilterBy, 1, 0);
            tblSearch.Controls.Add(txtSearch, 0, 1);
            tblSearch.Controls.Add(hostFilter, 1, 1);
            tblSearch.Dock = DockStyle.Fill;
            tblSearch.Location = new Point(14, 10);
            tblSearch.Margin = new Padding(0);
            tblSearch.Name = "tblSearch";
            tblSearch.RowCount = 2;
            tblSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSearch.Size = new Size(426, 76);
            tblSearch.TabIndex = 10;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(102, 106, 126);
            lblSearch.Location = new Point(6, 2);
            lblSearch.Margin = new Padding(6, 0, 0, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(44, 16);
            lblSearch.TabIndex = 11;
            lblSearch.Text = "Search";
            // 
            // lblFilterBy
            // 
            lblFilterBy.Anchor = AnchorStyles.Left;
            lblFilterBy.AutoSize = true;
            lblFilterBy.BackColor = Color.Transparent;
            lblFilterBy.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFilterBy.ForeColor = Color.FromArgb(102, 106, 126);
            lblFilterBy.Location = new Point(252, 2);
            lblFilterBy.Margin = new Padding(6, 0, 0, 0);
            lblFilterBy.Name = "lblFilterBy";
            lblFilterBy.Size = new Size(51, 16);
            lblFilterBy.TabIndex = 12;
            lblFilterBy.Text = "Filter by";
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Location = new Point(0, 20);
            txtSearch.Margin = new Padding(0, 0, 8, 0);
            txtSearch.MaxLength = 32767;
            txtSearch.MinimumSize = new Size(60, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Drake Remoray";
            txtSearch.Size = new Size(238, 56);
            txtSearch.TabIndex = 13;
            // 
            // hostFilter
            // 
            hostFilter.BackColor = Color.Transparent;
            hostFilter.CardColor = Color.FromArgb(250, 247, 242);
            hostFilter.Controls.Add(cmbFilter);
            hostFilter.Dock = DockStyle.Fill;
            hostFilter.Location = new Point(250, 28);
            hostFilter.Margin = new Padding(4, 8, 4, 8);
            hostFilter.MinimumSize = new Size(60, 48);
            hostFilter.Name = "hostFilter";
            hostFilter.Padding = new Padding(14, 9, 12, 0);
            hostFilter.Radius = 11;
            hostFilter.Shadow = false;
            hostFilter.Size = new Size(172, 48);
            hostFilter.TabIndex = 14;
            // 
            // cmbFilter
            // 
            cmbFilter.BackColor = Color.FromArgb(250, 247, 242);
            cmbFilter.Dock = DockStyle.Top;
            cmbFilter.FlatStyle = FlatStyle.Flat;
            cmbFilter.Font = new Font("Segoe UI Variable Text", 10.5F);
            cmbFilter.ForeColor = Color.FromArgb(43, 45, 66);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Alphabetical", "Profession", "Rating", "Years of experties", "Availability" });
            cmbFilter.Location = new Point(14, 9);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(146, 27);
            cmbFilter.TabIndex = 15;
            cmbFilter.Text = "Filter...";
            // 
            // flowDoctors
            // 
            flowDoctors.AutoScroll = true;
            flowDoctors.BackColor = Color.Transparent;
            flowDoctors.Controls.Add(doctorCardSample1);
            flowDoctors.Controls.Add(doctorCardSample2);
            flowDoctors.Controls.Add(doctorCardSample3);
            flowDoctors.Controls.Add(doctorCardSample4);
            flowDoctors.Controls.Add(doctorCardSample5);
            flowDoctors.Dock = DockStyle.Fill;
            flowDoctors.FlowDirection = FlowDirection.TopDown;
            flowDoctors.Location = new Point(0, 132);
            flowDoctors.Margin = new Padding(0, 4, 0, 0);
            flowDoctors.Name = "flowDoctors";
            flowDoctors.Size = new Size(452, 603);
            flowDoctors.TabIndex = 16;
            flowDoctors.WrapContents = false;
            // 
            // doctorCardSample1
            // 
            doctorCardSample1.BackColor = Color.Transparent;
            doctorCardSample1.DoctorImage = Properties.Resources.Drake_Remoray;
            doctorCardSample1.DoctorName = "Drake Remoray";
            doctorCardSample1.DoctorProfession = "Surgeon";
            doctorCardSample1.DoctorRoom = "R301";
            doctorCardSample1.Font = new Font("Segoe UI Variable Text", 9F);
            doctorCardSample1.Location = new Point(0, 0);
            doctorCardSample1.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample1.Name = "doctorCardSample1";
            doctorCardSample1.Size = new Size(440, 104);
            doctorCardSample1.TabIndex = 17;
            // 
            // doctorCardSample2
            // 
            doctorCardSample2.BackColor = Color.Transparent;
            doctorCardSample2.DoctorImage = Properties.Resources.Elena_Rostova;
            doctorCardSample2.DoctorName = "Elena Rostova";
            doctorCardSample2.DoctorProfession = "Cardiologist";
            doctorCardSample2.DoctorRoom = "R302";
            doctorCardSample2.Font = new Font("Segoe UI Variable Text", 9F);
            doctorCardSample2.Location = new Point(0, 108);
            doctorCardSample2.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample2.Name = "doctorCardSample2";
            doctorCardSample2.Size = new Size(440, 104);
            doctorCardSample2.TabIndex = 18;
            // 
            // doctorCardSample3
            // 
            doctorCardSample3.BackColor = Color.Transparent;
            doctorCardSample3.DoctorImage = Properties.Resources.Marcus_Vence;
            doctorCardSample3.DoctorName = "Marcus Vance";
            doctorCardSample3.DoctorProfession = "Neurologist";
            doctorCardSample3.DoctorRoom = "R415";
            doctorCardSample3.Font = new Font("Segoe UI Variable Text", 9F);
            doctorCardSample3.Location = new Point(0, 216);
            doctorCardSample3.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample3.Name = "doctorCardSample3";
            doctorCardSample3.Size = new Size(440, 104);
            doctorCardSample3.TabIndex = 19;
            // 
            // doctorCardSample4
            // 
            doctorCardSample4.BackColor = Color.Transparent;
            doctorCardSample4.DoctorImage = Properties.Resources.Aisha_Rahman;
            doctorCardSample4.DoctorName = "Aisha Rahman";
            doctorCardSample4.DoctorProfession = "Pediatrician";
            doctorCardSample4.DoctorRoom = "R112";
            doctorCardSample4.Font = new Font("Segoe UI Variable Text", 9F);
            doctorCardSample4.Location = new Point(0, 324);
            doctorCardSample4.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample4.Name = "doctorCardSample4";
            doctorCardSample4.Size = new Size(440, 104);
            doctorCardSample4.TabIndex = 20;
            // 
            // doctorCardSample5
            // 
            doctorCardSample5.BackColor = Color.Transparent;
            doctorCardSample5.DoctorImage = Properties.Resources.Julian_Mercer;
            doctorCardSample5.DoctorName = "Julian Mercer";
            doctorCardSample5.DoctorProfession = "Dermatologist";
            doctorCardSample5.DoctorRoom = "R224";
            doctorCardSample5.Font = new Font("Segoe UI Variable Text", 9F);
            doctorCardSample5.Location = new Point(0, 432);
            doctorCardSample5.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample5.Name = "doctorCardSample5";
            doctorCardSample5.Size = new Size(440, 104);
            doctorCardSample5.TabIndex = 21;
            // 
            // tblTimetableCol
            // 
            tblTimetableCol.BackColor = Color.Transparent;
            tblTimetableCol.ColumnCount = 1;
            tblTimetableCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTimetableCol.Controls.Add(cardTimetable, 0, 0);
            tblTimetableCol.Controls.Add(cardWeek, 0, 1);
            tblTimetableCol.Dock = DockStyle.Fill;
            tblTimetableCol.Location = new Point(460, 0);
            tblTimetableCol.Margin = new Padding(0);
            tblTimetableCol.Name = "tblTimetableCol";
            tblTimetableCol.RowCount = 2;
            tblTimetableCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
            tblTimetableCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTimetableCol.Size = new Size(864, 735);
            tblTimetableCol.TabIndex = 22;
            // 
            // cardTimetable
            // 
            cardTimetable.BackColor = Color.Transparent;
            cardTimetable.Controls.Add(availabilityPicker);
            cardTimetable.Dock = DockStyle.Fill;
            cardTimetable.Location = new Point(0, 0);
            cardTimetable.Margin = new Padding(0, 0, 0, 4);
            cardTimetable.Name = "cardTimetable";
            cardTimetable.Padding = new Padding(20, 12, 20, 14);
            cardTimetable.Size = new Size(864, 336);
            cardTimetable.TabIndex = 23;
            // 
            // availabilityPicker
            // 
            availabilityPicker.BackColor = Color.Transparent;
            availabilityPicker.Dock = DockStyle.Fill;
            availabilityPicker.Font = new Font("Segoe UI Variable Text", 9F);
            availabilityPicker.Location = new Point(20, 12);
            availabilityPicker.MinimumSize = new Size(400, 330);
            availabilityPicker.Name = "availabilityPicker";
            availabilityPicker.Size = new Size(824, 330);
            availabilityPicker.TabIndex = 24;
            // 
            // cardWeek
            // 
            cardWeek.BackColor = Color.Transparent;
            cardWeek.Controls.Add(tblWeek);
            cardWeek.Dock = DockStyle.Fill;
            cardWeek.Location = new Point(0, 340);
            cardWeek.Margin = new Padding(0);
            cardWeek.Name = "cardWeek";
            cardWeek.Padding = new Padding(20, 14, 20, 16);
            cardWeek.Size = new Size(864, 395);
            cardWeek.TabIndex = 50;
            // 
            // tblWeek
            // 
            tblWeek.BackColor = Color.Transparent;
            tblWeek.ColumnCount = 1;
            tblWeek.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblWeek.Controls.Add(lblWeekCaption, 0, 0);
            tblWeek.Controls.Add(hostWeek, 0, 1);
            tblWeek.Dock = DockStyle.Fill;
            tblWeek.Location = new Point(20, 14);
            tblWeek.Margin = new Padding(0);
            tblWeek.Name = "tblWeek";
            tblWeek.RowCount = 2;
            tblWeek.RowStyles.Add(new RowStyle());
            tblWeek.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblWeek.Size = new Size(824, 365);
            tblWeek.TabIndex = 51;
            // 
            // lblWeekCaption
            // 
            lblWeekCaption.Anchor = AnchorStyles.Left;
            lblWeekCaption.AutoSize = true;
            lblWeekCaption.BackColor = Color.Transparent;
            lblWeekCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblWeekCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblWeekCaption.Location = new Point(0, 0);
            lblWeekCaption.Margin = new Padding(0, 0, 0, 8);
            lblWeekCaption.Name = "lblWeekCaption";
            lblWeekCaption.Size = new Size(79, 20);
            lblWeekCaption.TabIndex = 52;
            lblWeekCaption.Text = "This week";
            // 
            // hostWeek
            // 
            hostWeek.BackColor = Color.Transparent;
            hostWeek.Controls.Add(lvWeek);
            hostWeek.Dock = DockStyle.Fill;
            hostWeek.Location = new Point(0, 28);
            hostWeek.Margin = new Padding(0);
            hostWeek.Name = "hostWeek";
            hostWeek.Padding = new Padding(6);
            hostWeek.Radius = 11;
            hostWeek.Shadow = false;
            hostWeek.Size = new Size(824, 337);
            hostWeek.TabIndex = 53;
            // 
            // lvWeek
            // 
            lvWeek.Columns.AddRange(new ColumnHeader[] { colWeekDay, colWeekHours, colWeekPlace, colWeekNote });
            lvWeek.Dock = DockStyle.Fill;
            lvWeek.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvWeek.FullRowSelect = true;
            lvWeek.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvWeek.Items.AddRange(new ListViewItem[] { listViewItem8, listViewItem9, listViewItem10, listViewItem11, listViewItem12, listViewItem13, listViewItem14 });
            lvWeek.Location = new Point(6, 6);
            lvWeek.Name = "lvWeek";
            lvWeek.Size = new Size(812, 325);
            lvWeek.TabIndex = 54;
            lvWeek.UseCompatibleStateImageBehavior = false;
            lvWeek.View = View.Details;
            // 
            // colWeekDay
            // 
            colWeekDay.Text = "Day";
            colWeekDay.Width = 200;
            // 
            // colWeekHours
            // 
            colWeekHours.Text = "Hours";
            colWeekHours.Width = 160;
            // 
            // colWeekPlace
            // 
            colWeekPlace.Text = "Where";
            colWeekPlace.Width = 150;
            // 
            // colWeekNote
            // 
            colWeekNote.Text = "Session";
            colWeekNote.Width = 180;
            // 
            // DoctorTimingsView
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(tblRoot);
            Name = "DoctorTimingsView";
            Size = new Size(1324, 808);
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            flowHeader.PerformLayout();
            tblBody.ResumeLayout(false);
            tblDoctorsCol.ResumeLayout(false);
            tblDoctorsCol.PerformLayout();
            cardSearch.ResumeLayout(false);
            tblSearch.ResumeLayout(false);
            tblSearch.PerformLayout();
            hostFilter.ResumeLayout(false);
            flowDoctors.ResumeLayout(false);
            tblTimetableCol.ResumeLayout(false);
            cardTimetable.ResumeLayout(false);
            cardWeek.ResumeLayout(false);
            tblWeek.ResumeLayout(false);
            tblWeek.PerformLayout();
            hostWeek.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblHeader;
        private FlowLayoutPanel flowHeader;
        private Label lblPageTitle;
        private Label lblPageSub;
        private Panel pnldivider;
        private TableLayoutPanel tblBody;
        private TableLayoutPanel tblDoctorsCol;
        private Label lblCheckDocCaption;
        private CardPanel cardSearch;
        private TableLayoutPanel tblSearch;
        private Label lblSearch;
        private Label lblFilterBy;
        private RoundedInput txtSearch;
        private CardPanel hostFilter;
        private ComboBox cmbFilter;
        private FlowLayoutPanel flowDoctors;
        private DoctorCardView doctorCardSample1;
        private DoctorCardView doctorCardSample2;
        private DoctorCardView doctorCardSample3;
        private DoctorCardView doctorCardSample4;
        private DoctorCardView doctorCardSample5;
        private TableLayoutPanel tblTimetableCol;
        private CardPanel cardTimetable;
        private AvailabilityPickerView availabilityPicker;
        private CardPanel cardWeek;
        private TableLayoutPanel tblWeek;
        private Label lblWeekCaption;
        private CardPanel hostWeek;
        private ListView lvWeek;
        private ColumnHeader colWeekDay;
        private ColumnHeader colWeekHours;
        private ColumnHeader colWeekPlace;
        private ColumnHeader colWeekNote;
    }
}
