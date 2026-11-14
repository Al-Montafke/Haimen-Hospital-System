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
            lblSummaryRoomCaption = new Label();
            lblSummaryRoom = new Label();
            lblSummaryLengthCaption = new Label();
            lblSummaryLength = new Label();
            lblSummaryWhereCaption = new Label();
            lblSummaryWhere = new Label();
            noticeArrive = new NoticeCard();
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
            pnlSummarySpacer = new Panel();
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
            tblBookButtons.SuspendLayout();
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
            tblHeader.ColumnCount = 2;
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tblHeader.RowCount = 1;
            tblHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblHeader.Controls.Add(flowHeader, 0, 0);
            tblHeader.Controls.Add(lblHookCaption, 1, 0);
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
            lblPageTitle.Text = "Book an appointment";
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
            lblPageSub.Text = "Pick a doctor, choose a free time, and tell us why you are coming in.";
            lblPageSub.Name = "lblPageSub";
            lblPageSub.TabIndex = 4;
            //
            // lblHookCaption
            //
            lblHookCaption.Anchor = AnchorStyles.Right;
            lblHookCaption.AutoSize = true;
            lblHookCaption.BackColor = Color.Transparent;
            lblHookCaption.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblHookCaption.ForeColor = Color.FromArgb(43, 119, 113);
            lblHookCaption.Margin = new Padding(0, 0, 4, 12);
            lblHookCaption.Text = "Always the best treatment";
            lblHookCaption.Name = "lblHookCaption";
            lblHookCaption.TabIndex = 5;
            //
            // pnldivider
            //
            pnldivider.Dock = DockStyle.Top;
            pnldivider.BackColor = Color.FromArgb(236, 229, 220);
            pnldivider.Margin = new Padding(0, 0, 0, 0);
            pnldivider.Size = new Size(100, 1);
            pnldivider.Name = "pnldivider";
            pnldivider.TabIndex = 6;
            //
            // tblBody
            //
            tblBody.Dock = DockStyle.Fill;
            tblBody.BackColor = Color.Transparent;
            tblBody.Margin = new Padding(0, 12, 0, 0);
            tblBody.ColumnCount = 3;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 460F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 560F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Controls.Add(tblDoctorsCol, 0, 0);
            tblBody.Controls.Add(tblMiddleCol, 1, 0);
            tblBody.Controls.Add(pnlSummary, 2, 0);
            tblBody.Name = "tblBody";
            tblBody.TabIndex = 7;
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
            tblDoctorsCol.Controls.Add(lblChooseCaption, 0, 0);
            tblDoctorsCol.Controls.Add(cardSearch, 0, 1);
            tblDoctorsCol.Controls.Add(flowDoctors, 0, 2);
            tblDoctorsCol.Name = "tblDoctorsCol";
            tblDoctorsCol.TabIndex = 8;
            //
            // lblChooseCaption
            //
            lblChooseCaption.Anchor = AnchorStyles.Left;
            lblChooseCaption.AutoSize = true;
            lblChooseCaption.BackColor = Color.Transparent;
            lblChooseCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblChooseCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblChooseCaption.Margin = new Padding(2, 0, 0, 8);
            lblChooseCaption.Text = "Choose your doctor";
            lblChooseCaption.Name = "lblChooseCaption";
            lblChooseCaption.TabIndex = 9;
            //
            // cardSearch
            //
            cardSearch.Dock = DockStyle.Fill;
            cardSearch.BackColor = Color.Transparent;
            cardSearch.Margin = new Padding(0, 0, 0, 0);
            cardSearch.Padding = new Padding(14, 10, 12, 14);
            cardSearch.Controls.Add(tblSearch);
            cardSearch.Name = "cardSearch";
            cardSearch.TabIndex = 10;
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
            tblSearch.TabIndex = 11;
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
            lblSearch.TabIndex = 12;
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
            lblFilterBy.TabIndex = 13;
            //
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Margin = new Padding(0, 0, 8, 0);
            txtSearch.MinimumSize = new Size(60, 48);
            txtSearch.PlaceholderText = "Drake Remoray";
            txtSearch.Size = new Size(240, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.TabIndex = 14;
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
            hostFilter.TabIndex = 15;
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
            cmbFilter.TabIndex = 16;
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
            flowDoctors.TabIndex = 17;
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
            doctorCardSample1.TabIndex = 18;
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
            doctorCardSample2.TabIndex = 19;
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
            doctorCardSample3.TabIndex = 20;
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
            doctorCardSample4.TabIndex = 21;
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
            doctorCardSample5.TabIndex = 22;
            //
            // tblMiddleCol
            //
            tblMiddleCol.Dock = DockStyle.Fill;
            tblMiddleCol.BackColor = Color.Transparent;
            tblMiddleCol.Margin = new Padding(0, 0, 8, 0);
            tblMiddleCol.ColumnCount = 1;
            tblMiddleCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMiddleCol.RowCount = 2;
            tblMiddleCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 340F));
            tblMiddleCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMiddleCol.Controls.Add(cardTimetable, 0, 0);
            tblMiddleCol.Controls.Add(cardReason, 0, 1);
            tblMiddleCol.Name = "tblMiddleCol";
            tblMiddleCol.TabIndex = 23;
            //
            // cardTimetable
            //
            cardTimetable.Dock = DockStyle.Fill;
            cardTimetable.BackColor = Color.Transparent;
            cardTimetable.Margin = new Padding(0, 0, 0, 0);
            cardTimetable.Padding = new Padding(20, 12, 20, 14);
            cardTimetable.Controls.Add(availabilityPicker);
            cardTimetable.Name = "cardTimetable";
            cardTimetable.TabIndex = 24;
            //
            // availabilityPicker
            //
            availabilityPicker.Dock = DockStyle.Fill;
            availabilityPicker.Size = new Size(480, 330);
            availabilityPicker.Name = "availabilityPicker";
            availabilityPicker.TabIndex = 25;
            //
            // cardReason
            //
            cardReason.Dock = DockStyle.Fill;
            cardReason.BackColor = Color.Transparent;
            cardReason.Margin = new Padding(0, 0, 0, 0);
            cardReason.Padding = new Padding(20, 16, 20, 20);
            cardReason.Controls.Add(tblReason);
            cardReason.Name = "cardReason";
            cardReason.TabIndex = 26;
            //
            // tblReason
            //
            tblReason.Dock = DockStyle.Fill;
            tblReason.BackColor = Color.Transparent;
            tblReason.Margin = new Padding(0, 0, 0, 0);
            tblReason.ColumnCount = 1;
            tblReason.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblReason.RowCount = 2;
            tblReason.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblReason.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblReason.Controls.Add(lblReasonCaption, 0, 0);
            tblReason.Controls.Add(hostReason, 0, 1);
            tblReason.Name = "tblReason";
            tblReason.TabIndex = 27;
            //
            // lblReasonCaption
            //
            lblReasonCaption.Anchor = AnchorStyles.Left;
            lblReasonCaption.AutoSize = true;
            lblReasonCaption.BackColor = Color.Transparent;
            lblReasonCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblReasonCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblReasonCaption.Margin = new Padding(0, 0, 0, 8);
            lblReasonCaption.Text = "Reason for visit";
            lblReasonCaption.Name = "lblReasonCaption";
            lblReasonCaption.TabIndex = 28;
            //
            // hostReason
            //
            hostReason.Dock = DockStyle.Fill;
            hostReason.BackColor = Color.Transparent;
            hostReason.BorderColor = Color.FromArgb(236, 229, 220);
            hostReason.CardColor = Color.FromArgb(250, 247, 242);
            hostReason.Margin = new Padding(4, 4, 4, 4);
            hostReason.Padding = new Padding(14, 10, 10, 10);
            hostReason.Radius = 11;
            hostReason.Shadow = false;
            hostReason.Controls.Add(txtReason);
            hostReason.Name = "hostReason";
            hostReason.TabIndex = 29;
            //
            // txtReason
            //
            txtReason.BackColor = Color.FromArgb(250, 247, 242);
            txtReason.BorderStyle = BorderStyle.None;
            txtReason.Dock = DockStyle.Fill;
            txtReason.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtReason.ForeColor = Color.FromArgb(43, 45, 66);
            txtReason.Multiline = true;
            txtReason.PlaceholderText = "Tell the doctor what brings you in.";
            txtReason.Name = "txtReason";
            txtReason.TabIndex = 30;
            //
            // pnlSummary
            //
            pnlSummary.Dock = DockStyle.Fill;
            pnlSummary.BackColor = Color.Transparent;
            pnlSummary.Margin = new Padding(0, 0, 0, 0);
            pnlSummary.Padding = new Padding(20, 16, 20, 18);
            pnlSummary.Controls.Add(tblSummary);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.TabIndex = 31;
            //
            // tblSummary
            //
            tblSummary.Dock = DockStyle.Fill;
            tblSummary.BackColor = Color.Transparent;
            tblSummary.Margin = new Padding(0, 0, 0, 0);
            tblSummary.ColumnCount = 1;
            tblSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSummary.RowCount = 5;
            tblSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 268F));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblSummary.Controls.Add(lblSummaryTitle, 0, 0);
            tblSummary.Controls.Add(tblSummaryRows, 0, 1);
            tblSummary.Controls.Add(pnlSummarySpacer, 0, 2);
            tblSummary.Controls.Add(pnlBookDivider, 0, 3);
            tblSummary.Controls.Add(tblBookButtons, 0, 4);
            tblSummary.Name = "tblSummary";
            tblSummary.TabIndex = 32;
            //
            // lblSummaryTitle
            //
            lblSummaryTitle.Anchor = AnchorStyles.Left;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.BackColor = Color.Transparent;
            lblSummaryTitle.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblSummaryTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryTitle.Margin = new Padding(0, 0, 0, 10);
            lblSummaryTitle.Text = "Summary";
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.TabIndex = 33;
            //
            // tblSummaryRows
            //
            tblSummaryRows.Dock = DockStyle.Fill;
            tblSummaryRows.BackColor = Color.Transparent;
            tblSummaryRows.Margin = new Padding(0, 0, 0, 0);
            tblSummaryRows.ColumnCount = 2;
            tblSummaryRows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tblSummaryRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSummaryRows.RowCount = 6;
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblSummaryRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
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
            tblSummaryRows.Name = "tblSummaryRows";
            tblSummaryRows.TabIndex = 34;
            //
            // lblSummaryDoctorCaption
            //
            lblSummaryDoctorCaption.Anchor = AnchorStyles.Left;
            lblSummaryDoctorCaption.AutoSize = true;
            lblSummaryDoctorCaption.BackColor = Color.Transparent;
            lblSummaryDoctorCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryDoctorCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryDoctorCaption.Text = "DOCTOR";
            lblSummaryDoctorCaption.Name = "lblSummaryDoctorCaption";
            lblSummaryDoctorCaption.TabIndex = 35;
            //
            // lblSummaryDoctor
            //
            lblSummaryDoctor.Anchor = AnchorStyles.Left;
            lblSummaryDoctor.AutoSize = true;
            lblSummaryDoctor.BackColor = Color.Transparent;
            lblSummaryDoctor.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryDoctor.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryDoctor.Text = "Drake Remoray, Surgeon";
            lblSummaryDoctor.Name = "lblSummaryDoctor";
            lblSummaryDoctor.TabIndex = 36;
            //
            // lblSummaryDateCaption
            //
            lblSummaryDateCaption.Anchor = AnchorStyles.Left;
            lblSummaryDateCaption.AutoSize = true;
            lblSummaryDateCaption.BackColor = Color.Transparent;
            lblSummaryDateCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryDateCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryDateCaption.Text = "DATE";
            lblSummaryDateCaption.Name = "lblSummaryDateCaption";
            lblSummaryDateCaption.TabIndex = 37;
            //
            // lblSummaryDate
            //
            lblSummaryDate.Anchor = AnchorStyles.Left;
            lblSummaryDate.AutoSize = true;
            lblSummaryDate.BackColor = Color.Transparent;
            lblSummaryDate.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryDate.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryDate.Text = "Mon 16 Nov 2026";
            lblSummaryDate.Name = "lblSummaryDate";
            lblSummaryDate.TabIndex = 38;
            //
            // lblSummaryTimeCaption
            //
            lblSummaryTimeCaption.Anchor = AnchorStyles.Left;
            lblSummaryTimeCaption.AutoSize = true;
            lblSummaryTimeCaption.BackColor = Color.Transparent;
            lblSummaryTimeCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryTimeCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryTimeCaption.Text = "TIME";
            lblSummaryTimeCaption.Name = "lblSummaryTimeCaption";
            lblSummaryTimeCaption.TabIndex = 39;
            //
            // lblSummaryTime
            //
            lblSummaryTime.Anchor = AnchorStyles.Left;
            lblSummaryTime.AutoSize = true;
            lblSummaryTime.BackColor = Color.Transparent;
            lblSummaryTime.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryTime.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryTime.Text = "09:00 - 09:30";
            lblSummaryTime.Name = "lblSummaryTime";
            lblSummaryTime.TabIndex = 40;
            //
            // pnlSummarySpacer
            //
            pnlSummarySpacer.Dock = DockStyle.Fill;
            pnlSummarySpacer.BackColor = Color.Transparent;
            pnlSummarySpacer.Margin = new Padding(0, 0, 0, 0);
            pnlSummarySpacer.Controls.Add(noticeArrive);
            pnlSummarySpacer.Name = "pnlSummarySpacer";
            pnlSummarySpacer.TabIndex = 41;
            //
            // lblSummaryRoomCaption
            //
            lblSummaryRoomCaption.Anchor = AnchorStyles.Left;
            lblSummaryRoomCaption.AutoSize = true;
            lblSummaryRoomCaption.BackColor = Color.Transparent;
            lblSummaryRoomCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryRoomCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryRoomCaption.Text = "ROOM";
            lblSummaryRoomCaption.Name = "lblSummaryRoomCaption";
            lblSummaryRoomCaption.TabIndex = 60;
            //
            // lblSummaryRoom
            //
            lblSummaryRoom.Anchor = AnchorStyles.Left;
            lblSummaryRoom.AutoSize = true;
            lblSummaryRoom.BackColor = Color.Transparent;
            lblSummaryRoom.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryRoom.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryRoom.Text = "R301";
            lblSummaryRoom.Name = "lblSummaryRoom";
            lblSummaryRoom.TabIndex = 61;
            //
            // lblSummaryLengthCaption
            //
            lblSummaryLengthCaption.Anchor = AnchorStyles.Left;
            lblSummaryLengthCaption.AutoSize = true;
            lblSummaryLengthCaption.BackColor = Color.Transparent;
            lblSummaryLengthCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryLengthCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryLengthCaption.Text = "LENGTH";
            lblSummaryLengthCaption.Name = "lblSummaryLengthCaption";
            lblSummaryLengthCaption.TabIndex = 62;
            //
            // lblSummaryLength
            //
            lblSummaryLength.Anchor = AnchorStyles.Left;
            lblSummaryLength.AutoSize = true;
            lblSummaryLength.BackColor = Color.Transparent;
            lblSummaryLength.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryLength.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryLength.Text = "30 minutes";
            lblSummaryLength.Name = "lblSummaryLength";
            lblSummaryLength.TabIndex = 63;
            //
            // lblSummaryWhereCaption
            //
            lblSummaryWhereCaption.Anchor = AnchorStyles.Left;
            lblSummaryWhereCaption.AutoSize = true;
            lblSummaryWhereCaption.BackColor = Color.Transparent;
            lblSummaryWhereCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSummaryWhereCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSummaryWhereCaption.Text = "WHERE";
            lblSummaryWhereCaption.Name = "lblSummaryWhereCaption";
            lblSummaryWhereCaption.TabIndex = 64;
            //
            // lblSummaryWhere
            //
            lblSummaryWhere.Anchor = AnchorStyles.Left;
            lblSummaryWhere.AutoSize = true;
            lblSummaryWhere.BackColor = Color.Transparent;
            lblSummaryWhere.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblSummaryWhere.ForeColor = Color.FromArgb(43, 45, 66);
            lblSummaryWhere.Text = "Level 3, East wing";
            lblSummaryWhere.Name = "lblSummaryWhere";
            lblSummaryWhere.TabIndex = 65;
            //
            // noticeArrive
            //
            noticeArrive.Dock = DockStyle.Top;
            noticeArrive.IconGlyph = "";
            noticeArrive.Message = "Please arrive ten minutes early. You can reschedule up to a day before.";
            noticeArrive.Size = new Size(300, 92);
            noticeArrive.Name = "noticeArrive";
            noticeArrive.TabIndex = 66;
            //
            // pnlBookDivider
            //
            pnlBookDivider.Dock = DockStyle.Fill;
            pnlBookDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlBookDivider.Margin = new Padding(0, 0, 0, 0);
            pnlBookDivider.Size = new Size(100, 1);
            pnlBookDivider.Name = "pnlBookDivider";
            pnlBookDivider.TabIndex = 42;
            //
            // tblBookButtons
            //
            tblBookButtons.Dock = DockStyle.Fill;
            tblBookButtons.BackColor = Color.Transparent;
            tblBookButtons.Margin = new Padding(0, 0, 0, 0);
            tblBookButtons.ColumnCount = 2;
            tblBookButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tblBookButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tblBookButtons.RowCount = 1;
            tblBookButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBookButtons.Controls.Add(btnBookCancel, 0, 0);
            tblBookButtons.Controls.Add(btnBookConfirm, 1, 0);
            tblBookButtons.Name = "tblBookButtons";
            tblBookButtons.TabIndex = 43;
            //
            // btnBookCancel
            //
            btnBookCancel.Dock = DockStyle.Fill;
            btnBookCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBookCancel.Margin = new Padding(0, 8, 8, 0);
            btnBookCancel.Size = new Size(104, 44);
            btnBookCancel.Text = "Cancel";
            btnBookCancel.Variant = ButtonVariant.Ghost;
            btnBookCancel.Name = "btnBookCancel";
            btnBookCancel.TabIndex = 44;
            //
            // btnBookConfirm
            //
            btnBookConfirm.Dock = DockStyle.Fill;
            btnBookConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnBookConfirm.Margin = new Padding(0, 8, 0, 0);
            btnBookConfirm.Size = new Size(160, 44);
            btnBookConfirm.Text = "Confirm booking";
            btnBookConfirm.Name = "btnBookConfirm";
            btnBookConfirm.TabIndex = 45;
            //
            // BookAppointmentView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1180, 720);
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "BookAppointmentView";
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            tblDoctorsCol.ResumeLayout(false);
            cardSearch.ResumeLayout(false);
            tblSearch.ResumeLayout(false);
            hostFilter.ResumeLayout(false);
            flowDoctors.ResumeLayout(false);
            tblMiddleCol.ResumeLayout(false);
            cardTimetable.ResumeLayout(false);
            cardReason.ResumeLayout(false);
            tblReason.ResumeLayout(false);
            hostReason.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            tblSummary.ResumeLayout(false);
            tblSummaryRows.ResumeLayout(false);
            tblBookButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            tblBody.PerformLayout();
            tblDoctorsCol.PerformLayout();
            cardSearch.PerformLayout();
            tblSearch.PerformLayout();
            hostFilter.PerformLayout();
            flowDoctors.PerformLayout();
            tblMiddleCol.PerformLayout();
            cardTimetable.PerformLayout();
            cardReason.PerformLayout();
            tblReason.PerformLayout();
            hostReason.PerformLayout();
            pnlSummary.PerformLayout();
            tblSummary.PerformLayout();
            tblSummaryRows.PerformLayout();
            tblBookButtons.PerformLayout();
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
