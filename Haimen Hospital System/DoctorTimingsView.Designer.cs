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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "Thursday 12 Nov", "09:00 - 16:00", "Clinic, R301", "Consultations" }, -1);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "Friday 13 Nov", "09:00 - 16:00", "Theatre 2", "Surgery list" }, -1);
            ListViewItem listViewItem3 = new ListViewItem(new string[] { "Saturday 14 Nov", "09:00 - 12:00", "Clinic, R301", "Walk-in clinic" }, -1);
            ListViewItem listViewItem4 = new ListViewItem(new string[] { "Sunday 15 Nov", "Day off", "", "Rest day" }, -1);
            ListViewItem listViewItem5 = new ListViewItem(new string[] { "Monday 16 Nov", "09:00 - 16:00", "Clinic, R301", "Consultations" }, -1);
            ListViewItem listViewItem6 = new ListViewItem(new string[] { "Tuesday 17 Nov", "09:00 - 16:00", "Theatre 2", "Surgery list" }, -1);
            ListViewItem listViewItem7 = new ListViewItem(new string[] { "Wednesday 18 Nov", "09:00 - 16:00", "Clinic, R301", "Follow-ups" }, -1);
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
            cardWeek = new CardPanel();
            tblWeek = new TableLayoutPanel();
            lblWeekCaption = new Label();
            hostWeek = new CardPanel();
            lvWeek = new ListView();
            colWeekDay = new ColumnHeader();
            colWeekHours = new ColumnHeader();
            colWeekPlace = new ColumnHeader();
            colWeekNote = new ColumnHeader();
            availabilityPicker = new AvailabilityPickerView();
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
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.Transparent;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 3;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(tblBody, 0, 2);
            tblRoot.Name = "tblRoot";
            tblRoot.TabIndex = 0;
            //
            // tblHeader
            //
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.BackColor = Color.Transparent;
            tblHeader.Margin = new Padding(0, 0, 0, 0);
            tblHeader.ColumnCount = 1;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblHeader.Controls.Add(flowHeader, 0, 0);
            tblHeader.Name = "tblHeader";
            tblHeader.TabIndex = 1;
            //
            // flowHeader
            //
            flowHeader.Dock = DockStyle.Fill;
            flowHeader.BackColor = Color.Transparent;
            flowHeader.FlowDirection = FlowDirection.TopDown;
            flowHeader.Margin = new Padding(0, 0, 0, 0);
            flowHeader.WrapContents = false;
            flowHeader.Controls.Add(lblPageTitle);
            flowHeader.Controls.Add(lblPageSub);
            flowHeader.Name = "flowHeader";
            flowHeader.TabIndex = 2;
            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblPageTitle.Margin = new Padding(0, 0, 0, 2);
            lblPageTitle.Text = "Doctor timings";
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.TabIndex = 3;
            //
            // lblPageSub
            //
            lblPageSub.AutoSize = true;
            lblPageSub.BackColor = Color.Transparent;
            lblPageSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblPageSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblPageSub.Margin = new Padding(2, 0, 0, 0);
            lblPageSub.Text = "See which days each doctor is in, and their working hours.";
            lblPageSub.Name = "lblPageSub";
            lblPageSub.TabIndex = 4;
            //
            // pnldivider
            //
            pnldivider.Dock = DockStyle.Top;
            pnldivider.BackColor = Color.FromArgb(236, 229, 220);
            pnldivider.Margin = new Padding(0, 0, 0, 0);
            pnldivider.Size = new Size(100, 1);
            pnldivider.Name = "pnldivider";
            pnldivider.TabIndex = 5;
            //
            // tblBody
            //
            tblBody.Dock = DockStyle.Fill;
            tblBody.BackColor = Color.Transparent;
            tblBody.Margin = new Padding(0, 12, 0, 0);
            tblBody.ColumnCount = 2;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Controls.Add(tblDoctorsCol, 0, 0);
            tblBody.Controls.Add(tblTimetableCol, 1, 0);
            tblBody.Name = "tblBody";
            tblBody.TabIndex = 6;
            //
            // tblDoctorsCol
            //
            tblDoctorsCol.Dock = DockStyle.Fill;
            tblDoctorsCol.BackColor = Color.Transparent;
            tblDoctorsCol.Margin = new Padding(0, 0, 8, 0);
            tblDoctorsCol.ColumnCount = 1;
            tblDoctorsCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDoctorsCol.RowCount = 3;
            tblDoctorsCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblDoctorsCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tblDoctorsCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblDoctorsCol.Controls.Add(lblCheckDocCaption, 0, 0);
            tblDoctorsCol.Controls.Add(cardSearch, 0, 1);
            tblDoctorsCol.Controls.Add(flowDoctors, 0, 2);
            tblDoctorsCol.Name = "tblDoctorsCol";
            tblDoctorsCol.TabIndex = 7;
            //
            // lblCheckDocCaption
            //
            lblCheckDocCaption.Anchor = AnchorStyles.Left;
            lblCheckDocCaption.AutoSize = true;
            lblCheckDocCaption.BackColor = Color.Transparent;
            lblCheckDocCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblCheckDocCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblCheckDocCaption.Margin = new Padding(2, 0, 0, 8);
            lblCheckDocCaption.Text = "Check our doctors' availability";
            lblCheckDocCaption.Name = "lblCheckDocCaption";
            lblCheckDocCaption.TabIndex = 8;
            //
            // cardSearch
            //
            cardSearch.Dock = DockStyle.Fill;
            cardSearch.BackColor = Color.Transparent;
            cardSearch.Margin = new Padding(0, 0, 0, 0);
            cardSearch.Padding = new Padding(14, 10, 12, 14);
            cardSearch.Controls.Add(tblSearch);
            cardSearch.Name = "cardSearch";
            cardSearch.TabIndex = 9;
            //
            // tblSearch
            //
            tblSearch.Dock = DockStyle.Fill;
            tblSearch.BackColor = Color.Transparent;
            tblSearch.Margin = new Padding(0, 0, 0, 0);
            tblSearch.ColumnCount = 2;
            tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tblSearch.RowCount = 2;
            tblSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSearch.Controls.Add(lblSearch, 0, 0);
            tblSearch.Controls.Add(lblFilterBy, 1, 0);
            tblSearch.Controls.Add(txtSearch, 0, 1);
            tblSearch.Controls.Add(hostFilter, 1, 1);
            tblSearch.Name = "tblSearch";
            tblSearch.TabIndex = 10;
            //
            // lblSearch
            //
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(102, 106, 126);
            lblSearch.Margin = new Padding(6, 0, 0, 0);
            lblSearch.Text = "Search";
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 11;
            //
            // lblFilterBy
            //
            lblFilterBy.Anchor = AnchorStyles.Left;
            lblFilterBy.AutoSize = true;
            lblFilterBy.BackColor = Color.Transparent;
            lblFilterBy.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblFilterBy.ForeColor = Color.FromArgb(102, 106, 126);
            lblFilterBy.Margin = new Padding(6, 0, 0, 0);
            lblFilterBy.Text = "Filter by";
            lblFilterBy.Name = "lblFilterBy";
            lblFilterBy.TabIndex = 12;
            //
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Margin = new Padding(0, 0, 8, 0);
            txtSearch.MinimumSize = new Size(60, 48);
            txtSearch.PlaceholderText = "Drake Remoray";
            txtSearch.Size = new Size(240, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.TabIndex = 13;
            //
            // hostFilter
            //
            hostFilter.Dock = DockStyle.Fill;
            hostFilter.BackColor = Color.Transparent;
            hostFilter.BorderColor = Color.FromArgb(236, 229, 220);
            hostFilter.CardColor = Color.FromArgb(250, 247, 242);
            hostFilter.Margin = new Padding(4, 8, 4, 8);
            hostFilter.Padding = new Padding(14, 9, 12, 0);
            hostFilter.Radius = 11;
            hostFilter.Shadow = false;
            hostFilter.Size = new Size(240, 48);
            hostFilter.MinimumSize = new Size(60, 48);
            hostFilter.Controls.Add(cmbFilter);
            hostFilter.Name = "hostFilter";
            hostFilter.TabIndex = 14;
            //
            // cmbFilter
            //
            cmbFilter.Dock = DockStyle.Top;
            cmbFilter.BackColor = Color.FromArgb(250, 247, 242);
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDown;
            cmbFilter.FlatStyle = FlatStyle.Flat;
            cmbFilter.Font = new Font("Segoe UI Variable Text", 10.5F);
            cmbFilter.ForeColor = Color.FromArgb(43, 45, 66);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Alphabetical", "Profession", "Rating", "Years of experties", "Availability" });
            cmbFilter.Text = "Filter...";
            cmbFilter.Name = "cmbFilter";
            cmbFilter.TabIndex = 15;
            //
            // flowDoctors
            //
            flowDoctors.Dock = DockStyle.Fill;
            flowDoctors.BackColor = Color.Transparent;
            flowDoctors.AutoScroll = true;
            flowDoctors.FlowDirection = FlowDirection.TopDown;
            flowDoctors.Margin = new Padding(0, 4, 0, 0);
            flowDoctors.WrapContents = false;
            flowDoctors.Controls.Add(doctorCardSample1);
            flowDoctors.Controls.Add(doctorCardSample2);
            flowDoctors.Controls.Add(doctorCardSample3);
            flowDoctors.Controls.Add(doctorCardSample4);
            flowDoctors.Controls.Add(doctorCardSample5);
            flowDoctors.Name = "flowDoctors";
            flowDoctors.TabIndex = 16;
            //
            // doctorCardSample1
            //
            doctorCardSample1.DoctorImage = Properties.Resources.Drake_Remoray;
            doctorCardSample1.DoctorName = "Drake Remoray";
            doctorCardSample1.DoctorProfession = "Surgeon";
            doctorCardSample1.DoctorRoom = "R301";
            doctorCardSample1.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample1.Size = new Size(440, 104);
            doctorCardSample1.Name = "doctorCardSample1";
            doctorCardSample1.TabIndex = 17;
            //
            // doctorCardSample2
            //
            doctorCardSample2.DoctorImage = Properties.Resources.Elena_Rostova;
            doctorCardSample2.DoctorName = "Elena Rostova";
            doctorCardSample2.DoctorProfession = "Cardiologist";
            doctorCardSample2.DoctorRoom = "R302";
            doctorCardSample2.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample2.Size = new Size(440, 104);
            doctorCardSample2.Name = "doctorCardSample2";
            doctorCardSample2.TabIndex = 18;
            //
            // doctorCardSample3
            //
            doctorCardSample3.DoctorImage = Properties.Resources.Marcus_Vence;
            doctorCardSample3.DoctorName = "Marcus Vance";
            doctorCardSample3.DoctorProfession = "Neurologist";
            doctorCardSample3.DoctorRoom = "R415";
            doctorCardSample3.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample3.Size = new Size(440, 104);
            doctorCardSample3.Name = "doctorCardSample3";
            doctorCardSample3.TabIndex = 19;
            //
            // doctorCardSample4
            //
            doctorCardSample4.DoctorImage = Properties.Resources.Aisha_Rahman;
            doctorCardSample4.DoctorName = "Aisha Rahman";
            doctorCardSample4.DoctorProfession = "Pediatrician";
            doctorCardSample4.DoctorRoom = "R112";
            doctorCardSample4.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample4.Size = new Size(440, 104);
            doctorCardSample4.Name = "doctorCardSample4";
            doctorCardSample4.TabIndex = 20;
            //
            // doctorCardSample5
            //
            doctorCardSample5.DoctorImage = Properties.Resources.Julian_Mercer;
            doctorCardSample5.DoctorName = "Julian Mercer";
            doctorCardSample5.DoctorProfession = "Dermatologist";
            doctorCardSample5.DoctorRoom = "R224";
            doctorCardSample5.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample5.Size = new Size(440, 104);
            doctorCardSample5.Name = "doctorCardSample5";
            doctorCardSample5.TabIndex = 21;
            //
            // tblTimetableCol
            //
            tblTimetableCol.Dock = DockStyle.Fill;
            tblTimetableCol.BackColor = Color.Transparent;
            tblTimetableCol.Margin = new Padding(0, 0, 0, 0);
            tblTimetableCol.ColumnCount = 1;
            tblTimetableCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTimetableCol.RowCount = 2;
            tblTimetableCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
            tblTimetableCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTimetableCol.Controls.Add(cardTimetable, 0, 0);
            tblTimetableCol.Controls.Add(cardWeek, 0, 1);
            tblTimetableCol.Name = "tblTimetableCol";
            tblTimetableCol.TabIndex = 22;
            //
            // cardTimetable
            //
            cardTimetable.Dock = DockStyle.Fill;
            cardTimetable.BackColor = Color.Transparent;
            cardTimetable.Margin = new Padding(0, 0, 0, 4);
            cardTimetable.Padding = new Padding(20, 12, 20, 14);
            cardTimetable.Controls.Add(availabilityPicker);
            cardTimetable.Name = "cardTimetable";
            cardTimetable.TabIndex = 23;
            //
            // availabilityPicker
            //
            availabilityPicker.Dock = DockStyle.Fill;
            availabilityPicker.Size = new Size(480, 330);
            availabilityPicker.Name = "availabilityPicker";
            availabilityPicker.TabIndex = 24;
            //
            // cardWeek
            //
            cardWeek.Dock = DockStyle.Fill;
            cardWeek.BackColor = Color.Transparent;
            cardWeek.Margin = new Padding(0, 0, 0, 0);
            cardWeek.Padding = new Padding(20, 14, 20, 16);
            cardWeek.Controls.Add(tblWeek);
            cardWeek.Name = "cardWeek";
            cardWeek.TabIndex = 50;
            //
            // tblWeek
            //
            tblWeek.Dock = DockStyle.Fill;
            tblWeek.BackColor = Color.Transparent;
            tblWeek.Margin = new Padding(0, 0, 0, 0);
            tblWeek.ColumnCount = 1;
            tblWeek.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblWeek.RowCount = 2;
            tblWeek.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblWeek.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblWeek.Controls.Add(lblWeekCaption, 0, 0);
            tblWeek.Controls.Add(hostWeek, 0, 1);
            tblWeek.Name = "tblWeek";
            tblWeek.TabIndex = 51;
            //
            // lblWeekCaption
            //
            lblWeekCaption.Anchor = AnchorStyles.Left;
            lblWeekCaption.AutoSize = true;
            lblWeekCaption.BackColor = Color.Transparent;
            lblWeekCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblWeekCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblWeekCaption.Margin = new Padding(0, 0, 0, 8);
            lblWeekCaption.Text = "This week";
            lblWeekCaption.Name = "lblWeekCaption";
            lblWeekCaption.TabIndex = 52;
            //
            // hostWeek
            //
            hostWeek.Dock = DockStyle.Fill;
            hostWeek.BackColor = Color.Transparent;
            hostWeek.BorderColor = Color.FromArgb(236, 229, 220);
            hostWeek.CardColor = Color.White;
            hostWeek.Margin = new Padding(0, 0, 0, 0);
            hostWeek.Padding = new Padding(6, 6, 6, 6);
            hostWeek.Radius = 11;
            hostWeek.Shadow = false;
            hostWeek.Controls.Add(lvWeek);
            hostWeek.Name = "hostWeek";
            hostWeek.TabIndex = 53;
            //
            // lvWeek
            //
            lvWeek.Columns.AddRange(new ColumnHeader[] { colWeekDay, colWeekHours, colWeekPlace, colWeekNote });
            lvWeek.Dock = DockStyle.Fill;
            lvWeek.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvWeek.FullRowSelect = true;
            lvWeek.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvWeek.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3, listViewItem4, listViewItem5, listViewItem6, listViewItem7 });
            lvWeek.UseCompatibleStateImageBehavior = false;
            lvWeek.View = View.Details;
            lvWeek.Name = "lvWeek";
            lvWeek.TabIndex = 54;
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
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "DoctorTimingsView";
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            tblDoctorsCol.ResumeLayout(false);
            cardSearch.ResumeLayout(false);
            tblSearch.ResumeLayout(false);
            hostFilter.ResumeLayout(false);
            flowDoctors.ResumeLayout(false);
            tblTimetableCol.ResumeLayout(false);
            cardTimetable.ResumeLayout(false);
            cardWeek.ResumeLayout(false);
            tblWeek.ResumeLayout(false);
            hostWeek.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            tblBody.PerformLayout();
            tblDoctorsCol.PerformLayout();
            cardSearch.PerformLayout();
            tblSearch.PerformLayout();
            hostFilter.PerformLayout();
            flowDoctors.PerformLayout();
            tblTimetableCol.PerformLayout();
            cardTimetable.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
