namespace Haimen_Hospital_System
{
    partial class BookAppointmentView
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
            components = new System.ComponentModel.Container();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tblRoot = new TableLayoutPanel();
            tblHeader = new TableLayoutPanel();
            flowHeader = new FlowLayoutPanel();
            lblPageTitle = new Label();
            lblPageSub = new Label();
            lblHookCaption = new Label();
            pnldivider = new Panel();
            tblBody = new TableLayoutPanel();
            tblDoctorsCol = new TableLayoutPanel();
            lblChooseCaption = new Label();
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
            tblMiddleCol = new TableLayoutPanel();
            cardTimetable = new CardPanel();
            availabilityPicker = new AvailabilityPickerView();
            cardReason = new CardPanel();
            tblReason = new TableLayoutPanel();
            lblReasonCaption = new Label();
            hostReason = new CardPanel();
            txtReason = new TextBox();
            pnlSummary = new CardPanel();
            tblSummary = new TableLayoutPanel();
            lblSummaryTitle = new Label();
            tblSummaryRows = new TableLayoutPanel();
            lblSummaryDoctorCaption = new Label();
            lblSummaryDoctor = new Label();
            lblSummaryDateCaption = new Label();
            lblSummaryDate = new Label();
            lblSummaryTimeCaption = new Label();
            lblSummaryTime = new Label();
            lblSummaryRoomCaption = new Label();
            lblSummaryRoom = new Label();
            lblSummaryLengthCaption = new Label();
            lblSummaryLength = new Label();
            lblSummaryWhereCaption = new Label();
            lblSummaryWhere = new Label();
            pnlSummarySpacer = new Panel();
            noticeArrive = new NoticeCard();
            pnlBookDivider = new Panel();
            tblBookButtons = new TableLayoutPanel();
            btnBookCancel = new ModernButton();
            btnBookConfirm = new ModernButton();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            tblBody.SuspendLayout();
            tblDoctorsCol.SuspendLayout();
            cardSearch.SuspendLayout();
            tblSearch.SuspendLayout();
            hostFilter.SuspendLayout();
            flowDoctors.SuspendLayout();
            tblMiddleCol.SuspendLayout();
            cardTimetable.SuspendLayout();
            cardReason.SuspendLayout();
            tblReason.SuspendLayout();
            hostReason.SuspendLayout();
            pnlSummary.SuspendLayout();
            tblSummary.SuspendLayout();
            tblSummaryRows.SuspendLayout();
            pnlSummarySpacer.SuspendLayout();
            tblBookButtons.SuspendLayout();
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
            tblHeader.ColumnCount = 2;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.ColumnStyles.Add(new ColumnStyle());
            tblHeader.Controls.Add(flowHeader, 0, 0);
            tblHeader.Controls.Add(lblHookCaption, 1, 0);
            tblHeader.Dock = DockStyle.Fill;
            tblHeader.Location = new Point(0, 0);
            tblHeader.Margin = new Padding(0);
            tblHeader.Name = "tblHeader";
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle());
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
            flowHeader.Size = new Size(1137, 100);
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
            lblPageTitle.Size = new Size(260, 32);
            lblPageTitle.TabIndex = 3;
            lblPageTitle.Text = "Book an appointment";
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
            lblPageSub.Size = new Size(423, 19);
            lblPageSub.TabIndex = 4;
            lblPageSub.Text = "Pick a doctor, choose a free time, and tell us why you are coming in.";
            // 
            // lblHookCaption
            // 
            lblHookCaption.Anchor = AnchorStyles.Right;
            lblHookCaption.AutoSize = true;
            lblHookCaption.BackColor = Color.Transparent;
            lblHookCaption.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblHookCaption.ForeColor = Color.FromArgb(43, 119, 113);
            lblHookCaption.Location = new Point(1137, 34);
            lblHookCaption.Margin = new Padding(0, 0, 4, 12);
            lblHookCaption.Name = "lblHookCaption";
            lblHookCaption.Size = new Size(183, 19);
            lblHookCaption.TabIndex = 5;
            lblHookCaption.Text = "Always the best treatment";
            // 
            // pnldivider
            // 
            pnldivider.BackColor = Color.FromArgb(236, 229, 220);
            pnldivider.Dock = DockStyle.Top;
            pnldivider.Location = new Point(0, 60);
            pnldivider.Margin = new Padding(0);
            pnldivider.Name = "pnldivider";
            pnldivider.Size = new Size(1324, 1);
            pnldivider.TabIndex = 6;
            // 
            // tblBody
            // 
            tblBody.BackColor = Color.Transparent;
            tblBody.ColumnCount = 3;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 560F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.Controls.Add(tblDoctorsCol, 0, 0);
            tblBody.Controls.Add(tblMiddleCol, 1, 0);
            tblBody.Controls.Add(pnlSummary, 2, 0);
            tblBody.Dock = DockStyle.Fill;
            tblBody.Location = new Point(0, 73);
            tblBody.Margin = new Padding(0, 12, 0, 0);
            tblBody.Name = "tblBody";
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Size = new Size(1324, 735);
            tblBody.TabIndex = 7;
            // 
            // tblDoctorsCol
            // 
            tblDoctorsCol.BackColor = Color.Transparent;
            tblDoctorsCol.ColumnCount = 1;
            tblDoctorsCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDoctorsCol.Controls.Add(lblChooseCaption, 0, 0);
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
            tblDoctorsCol.TabIndex = 8;
            // 
            // lblChooseCaption
            // 
            lblChooseCaption.Anchor = AnchorStyles.Left;
            lblChooseCaption.AutoSize = true;
            lblChooseCaption.BackColor = Color.Transparent;
            lblChooseCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblChooseCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblChooseCaption.Location = new Point(2, 0);
            lblChooseCaption.Margin = new Padding(2, 0, 0, 8);
            lblChooseCaption.Name = "lblChooseCaption";
            lblChooseCaption.Size = new Size(150, 20);
            lblChooseCaption.TabIndex = 9;
            lblChooseCaption.Text = "Choose your doctor";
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
            cardSearch.TabIndex = 10;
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
            tblSearch.TabIndex = 11;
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
            lblSearch.TabIndex = 12;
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
            lblFilterBy.TabIndex = 13;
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
            txtSearch.TabIndex = 14;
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
            hostFilter.TabIndex = 15;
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
            cmbFilter.TabIndex = 16;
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
            flowDoctors.TabIndex = 17;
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
            doctorCardSample1.TabIndex = 18;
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
            doctorCardSample2.TabIndex = 19;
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
            doctorCardSample3.TabIndex = 20;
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
            doctorCardSample4.TabIndex = 21;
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
            doctorCardSample5.TabIndex = 22;
            // 
            // tblMiddleCol
            // 
            tblMiddleCol.BackColor = Color.Transparent;
            tblMiddleCol.ColumnCount = 1;
            tblMiddleCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMiddleCol.Controls.Add(cardTimetable, 0, 0);
            tblMiddleCol.Controls.Add(cardReason, 0, 1);
            tblMiddleCol.Dock = DockStyle.Fill;
            tblMiddleCol.Location = new Point(460, 0);
            tblMiddleCol.Margin = new Padding(0, 0, 8, 0);
            tblMiddleCol.Name = "tblMiddleCol";
            tblMiddleCol.RowCount = 2;
            tblMiddleCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
            tblMiddleCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMiddleCol.Size = new Size(552, 735);
            tblMiddleCol.TabIndex = 23;
            // 
            // cardTimetable
            // 
            cardTimetable.BackColor = Color.Transparent;
            cardTimetable.Controls.Add(availabilityPicker);
            cardTimetable.Dock = DockStyle.Fill;
            cardTimetable.Location = new Point(0, 0);
            cardTimetable.Margin = new Padding(0);
            cardTimetable.Name = "cardTimetable";
            cardTimetable.Padding = new Padding(20, 12, 20, 14);
            cardTimetable.Size = new Size(552, 340);
            cardTimetable.TabIndex = 24;
            // 
            // availabilityPicker
            // 
            availabilityPicker.BackColor = Color.Transparent;
            availabilityPicker.Dock = DockStyle.Fill;
            availabilityPicker.Font = new Font("Segoe UI Variable Text", 9F);
            availabilityPicker.Location = new Point(20, 12);
            availabilityPicker.MinimumSize = new Size(400, 330);
            availabilityPicker.Name = "availabilityPicker";
            availabilityPicker.Size = new Size(512, 330);
            availabilityPicker.TabIndex = 25;
            // 
            // cardReason
            // 
            cardReason.BackColor = Color.Transparent;
            cardReason.Controls.Add(tblReason);
            cardReason.Dock = DockStyle.Fill;
            cardReason.Location = new Point(0, 340);
            cardReason.Margin = new Padding(0);
            cardReason.Name = "cardReason";
            cardReason.Padding = new Padding(20, 16, 20, 20);
            cardReason.Size = new Size(552, 395);
            cardReason.TabIndex = 26;
            // 
            // tblReason
            // 
            tblReason.BackColor = Color.Transparent;
            tblReason.ColumnCount = 1;
            tblReason.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblReason.Controls.Add(lblReasonCaption, 0, 0);
            tblReason.Controls.Add(hostReason, 0, 1);
            tblReason.Dock = DockStyle.Fill;
            tblReason.Location = new Point(20, 16);
            tblReason.Margin = new Padding(0);
            tblReason.Name = "tblReason";
            tblReason.RowCount = 2;
            tblReason.RowStyles.Add(new RowStyle());
            tblReason.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblReason.Size = new Size(512, 359);
            tblReason.TabIndex = 27;
            // 
            // lblReasonCaption
            // 
            lblReasonCaption.Anchor = AnchorStyles.Left;
            lblReasonCaption.AutoSize = true;
            lblReasonCaption.BackColor = Color.Transparent;
            lblReasonCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblReasonCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblReasonCaption.Location = new Point(0, 0);
            lblReasonCaption.Margin = new Padding(0, 0, 0, 8);
            lblReasonCaption.Name = "lblReasonCaption";
            lblReasonCaption.Size = new Size(118, 20);
            lblReasonCaption.TabIndex = 28;
            lblReasonCaption.Text = "Reason for visit";
            // 
            // hostReason
            // 
            hostReason.BackColor = Color.Transparent;
            hostReason.CardColor = Color.FromArgb(250, 247, 242);
            hostReason.Controls.Add(txtReason);
            hostReason.Dock = DockStyle.Fill;
            hostReason.Location = new Point(4, 32);
            hostReason.Margin = new Padding(4);
            hostReason.Name = "hostReason";
            hostReason.Padding = new Padding(14, 10, 10, 10);
            hostReason.Radius = 11;
            hostReason.Shadow = false;
            hostReason.Size = new Size(504, 323);
            hostReason.TabIndex = 29;
            // 
            // txtReason
            // 
            txtReason.BackColor = Color.FromArgb(250, 247, 242);
            txtReason.BorderStyle = BorderStyle.None;
            txtReason.Dock = DockStyle.Fill;
            txtReason.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtReason.ForeColor = Color.FromArgb(43, 45, 66);
            txtReason.Location = new Point(14, 10);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.PlaceholderText = "Tell the doctor what brings you in.";
            txtReason.Size = new Size(480, 303);
            txtReason.TabIndex = 30;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.Transparent;
            pnlSummary.Controls.Add(tblSummary);
            pnlSummary.Dock = DockStyle.Fill;
            pnlSummary.Location = new Point(1020, 0);
            pnlSummary.Margin = new Padding(0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(20, 16, 20, 18);
            pnlSummary.Size = new Size(304, 735);
            pnlSummary.TabIndex = 31;
            // 
            // tblSummary
            // 
            tblSummary.BackColor = Color.Transparent;
            tblSummary.ColumnCount = 1;
            tblSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSummary.Controls.Add(lblSummaryTitle, 0, 0);
            tblSummary.Controls.Add(tblSummaryRows, 0, 1);
            tblSummary.Controls.Add(pnlSummarySpacer, 0, 2);
            tblSummary.Controls.Add(pnlBookDivider, 0, 3);
            tblSummary.Controls.Add(tblBookButtons, 0, 4);
            tblSummary.Dock = DockStyle.Fill;
            tblSummary.Location = new Point(20, 16);
            tblSummary.Margin = new Padding(0);
            tblSummary.Name = "tblSummary";
            tblSummary.RowCount = 5;
            tblSummary.RowStyles.Add(new RowStyle());
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 268F));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblSummary.Size = new Size(264, 701);
            tblSummary.TabIndex = 32;
            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.Anchor = AnchorStyles.Left;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.BackColor = Color.Transparent;
            lblSummaryTitle.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblSummaryTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryTitle.Location = new Point(0, 0);
            lblSummaryTitle.Margin = new Padding(0, 0, 0, 10);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Size = new Size(78, 20);
            lblSummaryTitle.TabIndex = 33;
            lblSummaryTitle.Text = "Summary";
            // 
            // tblSummaryRows
            // 
            tblSummaryRows.BackColor = Color.Transparent;
            tblSummaryRows.ColumnCount = 2;
            tblSummaryRows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tblSummaryRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSummaryRows.Controls.Add(lblSummaryDoctorCaption, 0, 0);
            tblSummaryRows.Controls.Add(lblSummaryDoctor, 1, 0);
            tblSummaryRows.Controls.Add(lblSummaryDateCaption, 0, 1);
            tblSummaryRows.Controls.Add(lblSummaryDate, 1, 1);
            tblSummaryRows.Controls.Add(lblSummaryTimeCaption, 0, 2);
            tblSummaryRows.Controls.Add(lblSummaryTime, 1, 2);
            tblSummaryRows.Controls.Add(lblSummaryRoomCaption, 0, 3);
            tblSummaryRows.Controls.Add(lblSummaryRoom, 1, 3);
            tblSummaryRows.Controls.Add(lblSummaryLengthCaption, 0, 4);
            tblSummaryRows.Controls.Add(lblSummaryLength, 1, 4);
            tblSummaryRows.Controls.Add(lblSummaryWhereCaption, 0, 5);
            tblSummaryRows.Controls.Add(lblSummaryWhere, 1, 5);
            tblSummaryRows.Dock = DockStyle.Fill;
            tblSummaryRows.Location = new Point(0, 30);
            tblSummaryRows.Margin = new Padding(0);
            tblSummaryRows.Name = "tblSummaryRows";
            tblSummaryRows.RowCount = 6;
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.Size = new Size(264, 268);
            tblSummaryRows.TabIndex = 34;
            // 
            // lblSummaryDoctorCaption
            // 
            lblSummaryDoctorCaption.Anchor = AnchorStyles.Left;
            lblSummaryDoctorCaption.AutoSize = true;
            lblSummaryDoctorCaption.BackColor = Color.Transparent;
            lblSummaryDoctorCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryDoctorCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryDoctorCaption.Location = new Point(3, 14);
            lblSummaryDoctorCaption.Name = "lblSummaryDoctorCaption";
            lblSummaryDoctorCaption.Size = new Size(50, 15);
            lblSummaryDoctorCaption.TabIndex = 35;
            lblSummaryDoctorCaption.Text = "DOCTOR";
            // 
            // lblSummaryDoctor
            // 
            lblSummaryDoctor.Anchor = AnchorStyles.Left;
            lblSummaryDoctor.AutoSize = true;
            lblSummaryDoctor.BackColor = Color.Transparent;
            lblSummaryDoctor.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryDoctor.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryDoctor.Location = new Point(87, 3);
            lblSummaryDoctor.Name = "lblSummaryDoctor";
            lblSummaryDoctor.Size = new Size(122, 38);
            lblSummaryDoctor.TabIndex = 36;
            lblSummaryDoctor.Text = "Drake Remoray, Surgeon";
            // 
            // lblSummaryDateCaption
            // 
            lblSummaryDateCaption.Anchor = AnchorStyles.Left;
            lblSummaryDateCaption.AutoSize = true;
            lblSummaryDateCaption.BackColor = Color.Transparent;
            lblSummaryDateCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryDateCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryDateCaption.Location = new Point(3, 58);
            lblSummaryDateCaption.Name = "lblSummaryDateCaption";
            lblSummaryDateCaption.Size = new Size(34, 15);
            lblSummaryDateCaption.TabIndex = 37;
            lblSummaryDateCaption.Text = "DATE";
            // 
            // lblSummaryDate
            // 
            lblSummaryDate.Anchor = AnchorStyles.Left;
            lblSummaryDate.AutoSize = true;
            lblSummaryDate.BackColor = Color.Transparent;
            lblSummaryDate.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryDate.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryDate.Location = new Point(87, 56);
            lblSummaryDate.Name = "lblSummaryDate";
            lblSummaryDate.Size = new Size(125, 19);
            lblSummaryDate.TabIndex = 38;
            lblSummaryDate.Text = "Mon 16 Nov 2026";
            // 
            // lblSummaryTimeCaption
            // 
            lblSummaryTimeCaption.Anchor = AnchorStyles.Left;
            lblSummaryTimeCaption.AutoSize = true;
            lblSummaryTimeCaption.BackColor = Color.Transparent;
            lblSummaryTimeCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryTimeCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryTimeCaption.Location = new Point(3, 102);
            lblSummaryTimeCaption.Name = "lblSummaryTimeCaption";
            lblSummaryTimeCaption.Size = new Size(33, 15);
            lblSummaryTimeCaption.TabIndex = 39;
            lblSummaryTimeCaption.Text = "TIME";
            // 
            // lblSummaryTime
            // 
            lblSummaryTime.Anchor = AnchorStyles.Left;
            lblSummaryTime.AutoSize = true;
            lblSummaryTime.BackColor = Color.Transparent;
            lblSummaryTime.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryTime.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryTime.Location = new Point(87, 100);
            lblSummaryTime.Name = "lblSummaryTime";
            lblSummaryTime.Size = new Size(95, 19);
            lblSummaryTime.TabIndex = 40;
            lblSummaryTime.Text = "09:00 - 09:30";
            // 
            // lblSummaryRoomCaption
            // 
            lblSummaryRoomCaption.Anchor = AnchorStyles.Left;
            lblSummaryRoomCaption.AutoSize = true;
            lblSummaryRoomCaption.BackColor = Color.Transparent;
            lblSummaryRoomCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryRoomCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryRoomCaption.Location = new Point(3, 146);
            lblSummaryRoomCaption.Name = "lblSummaryRoomCaption";
            lblSummaryRoomCaption.Size = new Size(41, 15);
            lblSummaryRoomCaption.TabIndex = 60;
            lblSummaryRoomCaption.Text = "ROOM";
            // 
            // lblSummaryRoom
            // 
            lblSummaryRoom.Anchor = AnchorStyles.Left;
            lblSummaryRoom.AutoSize = true;
            lblSummaryRoom.BackColor = Color.Transparent;
            lblSummaryRoom.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryRoom.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryRoom.Location = new Point(87, 144);
            lblSummaryRoom.Name = "lblSummaryRoom";
            lblSummaryRoom.Size = new Size(40, 19);
            lblSummaryRoom.TabIndex = 61;
            lblSummaryRoom.Text = "R301";
            // 
            // lblSummaryLengthCaption
            // 
            lblSummaryLengthCaption.Anchor = AnchorStyles.Left;
            lblSummaryLengthCaption.AutoSize = true;
            lblSummaryLengthCaption.BackColor = Color.Transparent;
            lblSummaryLengthCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryLengthCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryLengthCaption.Location = new Point(3, 190);
            lblSummaryLengthCaption.Name = "lblSummaryLengthCaption";
            lblSummaryLengthCaption.Size = new Size(50, 15);
            lblSummaryLengthCaption.TabIndex = 62;
            lblSummaryLengthCaption.Text = "LENGTH";
            // 
            // lblSummaryLength
            // 
            lblSummaryLength.Anchor = AnchorStyles.Left;
            lblSummaryLength.AutoSize = true;
            lblSummaryLength.BackColor = Color.Transparent;
            lblSummaryLength.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryLength.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryLength.Location = new Point(87, 188);
            lblSummaryLength.Name = "lblSummaryLength";
            lblSummaryLength.Size = new Size(81, 19);
            lblSummaryLength.TabIndex = 63;
            lblSummaryLength.Text = "30 minutes";
            // 
            // lblSummaryWhereCaption
            // 
            lblSummaryWhereCaption.Anchor = AnchorStyles.Left;
            lblSummaryWhereCaption.AutoSize = true;
            lblSummaryWhereCaption.BackColor = Color.Transparent;
            lblSummaryWhereCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryWhereCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryWhereCaption.Location = new Point(3, 236);
            lblSummaryWhereCaption.Name = "lblSummaryWhereCaption";
            lblSummaryWhereCaption.Size = new Size(45, 15);
            lblSummaryWhereCaption.TabIndex = 64;
            lblSummaryWhereCaption.Text = "WHERE";
            // 
            // lblSummaryWhere
            // 
            lblSummaryWhere.Anchor = AnchorStyles.Left;
            lblSummaryWhere.AutoSize = true;
            lblSummaryWhere.BackColor = Color.Transparent;
            lblSummaryWhere.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryWhere.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryWhere.Location = new Point(87, 234);
            lblSummaryWhere.Name = "lblSummaryWhere";
            lblSummaryWhere.Size = new Size(126, 19);
            lblSummaryWhere.TabIndex = 65;
            lblSummaryWhere.Text = "Level 3, East wing";
            // 
            // pnlSummarySpacer
            // 
            pnlSummarySpacer.BackColor = Color.Transparent;
            pnlSummarySpacer.Controls.Add(noticeArrive);
            pnlSummarySpacer.Dock = DockStyle.Fill;
            pnlSummarySpacer.Location = new Point(0, 298);
            pnlSummarySpacer.Margin = new Padding(0);
            pnlSummarySpacer.Name = "pnlSummarySpacer";
            pnlSummarySpacer.Size = new Size(264, 342);
            pnlSummarySpacer.TabIndex = 41;
            // 
            // noticeArrive
            // 
            noticeArrive.BackColor = Color.Transparent;
            noticeArrive.Dock = DockStyle.Top;
            noticeArrive.Font = new Font("Segoe UI Variable Text", 10.5F);
            noticeArrive.IconGlyph = "";
            noticeArrive.Location = new Point(0, 0);
            noticeArrive.Message = "Please arrive ten minutes early. You can reschedule up to a day before.";
            noticeArrive.Name = "noticeArrive";
            noticeArrive.Size = new Size(264, 92);
            noticeArrive.TabIndex = 66;
            // 
            // pnlBookDivider
            // 
            pnlBookDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlBookDivider.Dock = DockStyle.Fill;
            pnlBookDivider.Location = new Point(0, 640);
            pnlBookDivider.Margin = new Padding(0);
            pnlBookDivider.Name = "pnlBookDivider";
            pnlBookDivider.Size = new Size(264, 1);
            pnlBookDivider.TabIndex = 42;
            // 
            // tblBookButtons
            // 
            tblBookButtons.BackColor = Color.Transparent;
            tblBookButtons.ColumnCount = 2;
            tblBookButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tblBookButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tblBookButtons.Controls.Add(btnBookCancel, 0, 0);
            tblBookButtons.Controls.Add(btnBookConfirm, 1, 0);
            tblBookButtons.Dock = DockStyle.Fill;
            tblBookButtons.Location = new Point(0, 641);
            tblBookButtons.Margin = new Padding(0);
            tblBookButtons.Name = "tblBookButtons";
            tblBookButtons.RowCount = 1;
            tblBookButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBookButtons.Size = new Size(264, 60);
            tblBookButtons.TabIndex = 43;
            // 
            // btnBookCancel
            // 
            btnBookCancel.Dock = DockStyle.Fill;
            btnBookCancel.FlatStyle = FlatStyle.Flat;
            btnBookCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBookCancel.Location = new Point(0, 8);
            btnBookCancel.Margin = new Padding(0, 8, 8, 0);
            btnBookCancel.Name = "btnBookCancel";
            btnBookCancel.Size = new Size(92, 52);
            btnBookCancel.TabIndex = 44;
            btnBookCancel.Text = "Cancel";
            btnBookCancel.Variant = ButtonVariant.Ghost;
            // 
            // btnBookConfirm
            // 
            btnBookConfirm.Dock = DockStyle.Fill;
            btnBookConfirm.FlatStyle = FlatStyle.Flat;
            btnBookConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBookConfirm.Location = new Point(100, 8);
            btnBookConfirm.Margin = new Padding(0, 8, 0, 0);
            btnBookConfirm.Name = "btnBookConfirm";
            btnBookConfirm.Size = new Size(164, 52);
            btnBookConfirm.TabIndex = 45;
            btnBookConfirm.Text = "Confirm booking";
            // 
            // BookAppointmentView
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1180, 720);
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(tblRoot);
            Name = "BookAppointmentView";
            Size = new Size(1324, 808);
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            tblHeader.PerformLayout();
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
            tblMiddleCol.ResumeLayout(false);
            cardTimetable.ResumeLayout(false);
            cardReason.ResumeLayout(false);
            tblReason.ResumeLayout(false);
            tblReason.PerformLayout();
            hostReason.ResumeLayout(false);
            hostReason.PerformLayout();
            pnlSummary.ResumeLayout(false);
            tblSummary.ResumeLayout(false);
            tblSummary.PerformLayout();
            tblSummaryRows.ResumeLayout(false);
            tblSummaryRows.PerformLayout();
            pnlSummarySpacer.ResumeLayout(false);
            tblBookButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtReason, ErrorIconAlignment.TopRight);
            errorProvider.SetIconPadding(txtReason, -20);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblHeader;
        private FlowLayoutPanel flowHeader;
        private Label lblPageTitle;
        private Label lblPageSub;
        private Label lblHookCaption;
        private Panel pnldivider;
        private TableLayoutPanel tblBody;
        private TableLayoutPanel tblDoctorsCol;
        private Label lblChooseCaption;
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
        private TableLayoutPanel tblMiddleCol;
        private CardPanel cardTimetable;
        private AvailabilityPickerView availabilityPicker;
        private CardPanel cardReason;
        private TableLayoutPanel tblReason;
        private Label lblReasonCaption;
        private CardPanel hostReason;
        private TextBox txtReason;
        private CardPanel pnlSummary;
        private TableLayoutPanel tblSummary;
        private Label lblSummaryTitle;
        private TableLayoutPanel tblSummaryRows;
        private Label lblSummaryDoctorCaption;
        private Label lblSummaryDoctor;
        private Label lblSummaryDateCaption;
        private Label lblSummaryDate;
        private Label lblSummaryTimeCaption;
        private Label lblSummaryTime;
        private Panel pnlSummarySpacer;
        private Panel pnlBookDivider;
        private TableLayoutPanel tblBookButtons;
        private ModernButton btnBookCancel;
        private ModernButton btnBookConfirm;
        private Label lblSummaryRoomCaption;
        private Label lblSummaryRoom;
        private Label lblSummaryLengthCaption;
        private Label lblSummaryLength;
        private Label lblSummaryWhereCaption;
        private Label lblSummaryWhere;
        private NoticeCard noticeArrive;
        private ErrorProvider errorProvider;
    }
}
