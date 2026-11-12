namespace Haimen_Hospital_System
{
    partial class MedicalRecordListView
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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "Spirometry report.pdf", "PDF", "27.5 KB", "Lung function results" }, -1);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "Peak flow chart.pdf", "PDF", "21.8 KB", "Two weeks of readings" }, -1);
            tblRoot = new TableLayoutPanel();
            tblHeader = new TableLayoutPanel();
            flowHeader = new FlowLayoutPanel();
            lblPageTitle = new Label();
            lblPageSub = new Label();
            pnldivider = new Panel();
            tblBody = new TableLayoutPanel();
            tblRecordsCol = new TableLayoutPanel();
            lblSearchCaption = new Label();
            cardSearch = new CardPanel();
            tblSearch = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new RoundedInput();
            flowRecords = new FlowLayoutPanel();
            recordCardView1 = new RecordCardView();
            recordCardView2 = new RecordCardView();
            recordCardView3 = new RecordCardView();
            recordCardView4 = new RecordCardView();
            pnlDetails = new CardPanel();
            tblDetails = new TableLayoutPanel();
            lblDetailsCaption = new Label();
            tblDoctorRow = new TableLayoutPanel();
            picDetailDoctor = new RoundPicture();
            tblDoctorInfo = new TableLayoutPanel();
            lblDetailNameCaption = new Label();
            lblDetailName = new Label();
            lblDetailProfessionCaption = new Label();
            lblDetailProfession = new Label();
            lblDetailRoomCaption = new Label();
            lblDetailRoom = new Label();
            pnlDetailsDivider = new Panel();
            tblRecordIds = new TableLayoutPanel();
            lblRecordNo = new Label();
            lblrecId = new Label();
            lblDateCaption = new Label();
            lbldate = new Label();
            pnlDiagnoses = new Panel();
            hostDetailDiagnoses = new CardPanel();
            txtDetailDiagnoses = new TextBox();
            lblDiagCaption = new Label();
            pnlPrescription = new Panel();
            hostDetailPrescription = new CardPanel();
            txtDetailPrescription = new TextBox();
            lblDetailPresCaption = new Label();
            pnlNotes = new Panel();
            hostDetailNotes = new CardPanel();
            txtDetailNotes = new TextBox();
            lblDetailNotesCaption = new Label();
            pnlAttachments = new Panel();
            hostAttachments = new CardPanel();
            lvDetailAttachments = new ListView();
            lblDetailAttachmentsCaption = new Label();
            colAttachName = new ColumnHeader();
            colAttachFormat = new ColumnHeader();
            colAttachSize = new ColumnHeader();
            colAttachDescription = new ColumnHeader();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            tblBody.SuspendLayout();
            tblRecordsCol.SuspendLayout();
            cardSearch.SuspendLayout();
            tblSearch.SuspendLayout();
            flowRecords.SuspendLayout();
            pnlDetails.SuspendLayout();
            tblDetails.SuspendLayout();
            tblDoctorRow.SuspendLayout();
            tblDoctorInfo.SuspendLayout();
            tblRecordIds.SuspendLayout();
            pnlDiagnoses.SuspendLayout();
            hostDetailDiagnoses.SuspendLayout();
            pnlPrescription.SuspendLayout();
            hostDetailPrescription.SuspendLayout();
            pnlNotes.SuspendLayout();
            hostDetailNotes.SuspendLayout();
            pnlAttachments.SuspendLayout();
            hostAttachments.SuspendLayout();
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
            lblPageTitle.Text = "Medical record";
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
            lblPageSub.Text = "Look a record up by its ID and read the full details.";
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
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 540F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Controls.Add(tblRecordsCol, 0, 0);
            tblBody.Controls.Add(pnlDetails, 1, 0);
            tblBody.Name = "tblBody";
            tblBody.TabIndex = 6;
            //
            // tblRecordsCol
            //
            tblRecordsCol.Dock = DockStyle.Fill;
            tblRecordsCol.BackColor = Color.Transparent;
            tblRecordsCol.Margin = new Padding(0, 0, 8, 0);
            tblRecordsCol.ColumnCount = 1;
            tblRecordsCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRecordsCol.RowCount = 3;
            tblRecordsCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblRecordsCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tblRecordsCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRecordsCol.Controls.Add(lblSearchCaption, 0, 0);
            tblRecordsCol.Controls.Add(cardSearch, 0, 1);
            tblRecordsCol.Controls.Add(flowRecords, 0, 2);
            tblRecordsCol.Name = "tblRecordsCol";
            tblRecordsCol.TabIndex = 7;
            //
            // lblSearchCaption
            //
            lblSearchCaption.Anchor = AnchorStyles.Left;
            lblSearchCaption.AutoSize = true;
            lblSearchCaption.BackColor = Color.Transparent;
            lblSearchCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblSearchCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblSearchCaption.Margin = new Padding(2, 0, 0, 8);
            lblSearchCaption.Text = "Record lookup (ID)";
            lblSearchCaption.Name = "lblSearchCaption";
            lblSearchCaption.TabIndex = 8;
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
            tblSearch.ColumnCount = 1;
            tblSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblSearch.RowCount = 2;
            tblSearch.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblSearch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSearch.Controls.Add(lblSearch, 0, 0);
            tblSearch.Controls.Add(txtSearch, 0, 1);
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
            // txtSearch
            //
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Margin = new Padding(0, 0, 0, 0);
            txtSearch.MinimumSize = new Size(60, 48);
            txtSearch.PlaceholderText = "ex: 12-040-2144...";
            txtSearch.Size = new Size(240, 48);
            txtSearch.Name = "txtSearch";
            txtSearch.TabIndex = 12;
            //
            // flowRecords
            //
            flowRecords.Dock = DockStyle.Fill;
            flowRecords.BackColor = Color.Transparent;
            flowRecords.AutoScroll = true;
            flowRecords.FlowDirection = FlowDirection.TopDown;
            flowRecords.Margin = new Padding(0, 4, 0, 0);
            flowRecords.WrapContents = false;
            flowRecords.Controls.Add(recordCardView1);
            flowRecords.Controls.Add(recordCardView2);
            flowRecords.Controls.Add(recordCardView3);
            flowRecords.Controls.Add(recordCardView4);
            flowRecords.Name = "flowRecords";
            flowRecords.TabIndex = 13;
            //
            // recordCardView1
            //
            recordCardView1.Margin = new Padding(0, 0, 0, 4);
            recordCardView1.Size = new Size(478, 132);
            recordCardView1.Name = "recordCardView1";
            recordCardView1.TabIndex = 14;
            //
            // recordCardView2
            //
            recordCardView2.Margin = new Padding(0, 0, 0, 4);
            recordCardView2.Size = new Size(478, 132);
            recordCardView2.Name = "recordCardView2";
            recordCardView2.TabIndex = 15;
            //
            // recordCardView3
            //
            recordCardView3.Margin = new Padding(0, 0, 0, 4);
            recordCardView3.Size = new Size(478, 132);
            recordCardView3.Name = "recordCardView3";
            recordCardView3.TabIndex = 16;
            //
            // recordCardView4
            //
            recordCardView4.Margin = new Padding(0, 0, 0, 4);
            recordCardView4.Size = new Size(478, 132);
            recordCardView4.Name = "recordCardView4";
            recordCardView4.TabIndex = 17;
            //
            // pnlDetails
            //
            pnlDetails.Dock = DockStyle.Fill;
            pnlDetails.BackColor = Color.Transparent;
            pnlDetails.Margin = new Padding(0, 0, 0, 0);
            pnlDetails.Padding = new Padding(22, 16, 22, 18);
            pnlDetails.Controls.Add(tblDetails);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.TabIndex = 18;
            //
            // tblDetails
            //
            tblDetails.Dock = DockStyle.Fill;
            tblDetails.BackColor = Color.Transparent;
            tblDetails.Margin = new Padding(0, 0, 0, 0);
            tblDetails.ColumnCount = 1;
            tblDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDetails.RowCount = 8;
            tblDetails.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tblDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tblDetails.Controls.Add(lblDetailsCaption, 0, 0);
            tblDetails.Controls.Add(tblDoctorRow, 0, 1);
            tblDetails.Controls.Add(pnlDetailsDivider, 0, 2);
            tblDetails.Controls.Add(tblRecordIds, 0, 3);
            tblDetails.Controls.Add(pnlDiagnoses, 0, 4);
            tblDetails.Controls.Add(pnlPrescription, 0, 5);
            tblDetails.Controls.Add(pnlNotes, 0, 6);
            tblDetails.Controls.Add(pnlAttachments, 0, 7);
            tblDetails.Name = "tblDetails";
            tblDetails.TabIndex = 19;
            //
            // lblDetailsCaption
            //
            lblDetailsCaption.Anchor = AnchorStyles.Left;
            lblDetailsCaption.AutoSize = true;
            lblDetailsCaption.BackColor = Color.Transparent;
            lblDetailsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblDetailsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblDetailsCaption.Margin = new Padding(0, 0, 0, 10);
            lblDetailsCaption.Text = "Record details";
            lblDetailsCaption.Name = "lblDetailsCaption";
            lblDetailsCaption.TabIndex = 20;
            //
            // tblDoctorRow
            //
            tblDoctorRow.Dock = DockStyle.Fill;
            tblDoctorRow.BackColor = Color.Transparent;
            tblDoctorRow.Margin = new Padding(0, 0, 0, 0);
            tblDoctorRow.ColumnCount = 2;
            tblDoctorRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            tblDoctorRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDoctorRow.RowCount = 1;
            tblDoctorRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblDoctorRow.Controls.Add(picDetailDoctor, 0, 0);
            tblDoctorRow.Controls.Add(tblDoctorInfo, 1, 0);
            tblDoctorRow.Name = "tblDoctorRow";
            tblDoctorRow.TabIndex = 21;
            //
            // picDetailDoctor
            //
            picDetailDoctor.Anchor = AnchorStyles.Left;
            picDetailDoctor.Circle = false;
            picDetailDoctor.Radius = 16;
            picDetailDoctor.Size = new Size(64, 64);
            picDetailDoctor.Name = "picDetailDoctor";
            picDetailDoctor.TabIndex = 22;
            //
            // tblDoctorInfo
            //
            tblDoctorInfo.Dock = DockStyle.Fill;
            tblDoctorInfo.BackColor = Color.Transparent;
            tblDoctorInfo.Margin = new Padding(8, 0, 0, 0);
            tblDoctorInfo.ColumnCount = 2;
            tblDoctorInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
            tblDoctorInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDoctorInfo.RowCount = 3;
            tblDoctorInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblDoctorInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblDoctorInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblDoctorInfo.Controls.Add(lblDetailNameCaption, 0, 0);
            tblDoctorInfo.Controls.Add(lblDetailName, 1, 0);
            tblDoctorInfo.Controls.Add(lblDetailProfessionCaption, 0, 1);
            tblDoctorInfo.Controls.Add(lblDetailProfession, 1, 1);
            tblDoctorInfo.Controls.Add(lblDetailRoomCaption, 0, 2);
            tblDoctorInfo.Controls.Add(lblDetailRoom, 1, 2);
            tblDoctorInfo.Name = "tblDoctorInfo";
            tblDoctorInfo.TabIndex = 23;
            //
            // lblDetailNameCaption
            //
            lblDetailNameCaption.Anchor = AnchorStyles.Left;
            lblDetailNameCaption.AutoSize = true;
            lblDetailNameCaption.BackColor = Color.Transparent;
            lblDetailNameCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblDetailNameCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDetailNameCaption.Text = "NAME";
            lblDetailNameCaption.Name = "lblDetailNameCaption";
            lblDetailNameCaption.TabIndex = 24;
            //
            // lblDetailName
            //
            lblDetailName.Anchor = AnchorStyles.Left;
            lblDetailName.AutoSize = true;
            lblDetailName.BackColor = Color.Transparent;
            lblDetailName.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblDetailName.ForeColor = Color.FromArgb(43, 45, 66);
            lblDetailName.Text = "Dr. Samir Haddad";
            lblDetailName.Name = "lblDetailName";
            lblDetailName.TabIndex = 25;
            //
            // lblDetailProfessionCaption
            //
            lblDetailProfessionCaption.Anchor = AnchorStyles.Left;
            lblDetailProfessionCaption.AutoSize = true;
            lblDetailProfessionCaption.BackColor = Color.Transparent;
            lblDetailProfessionCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblDetailProfessionCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDetailProfessionCaption.Text = "PROFESSION";
            lblDetailProfessionCaption.Name = "lblDetailProfessionCaption";
            lblDetailProfessionCaption.TabIndex = 26;
            //
            // lblDetailProfession
            //
            lblDetailProfession.Anchor = AnchorStyles.Left;
            lblDetailProfession.AutoSize = true;
            lblDetailProfession.BackColor = Color.Transparent;
            lblDetailProfession.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblDetailProfession.ForeColor = Color.FromArgb(43, 45, 66);
            lblDetailProfession.Text = "General Practitioner";
            lblDetailProfession.Name = "lblDetailProfession";
            lblDetailProfession.TabIndex = 27;
            //
            // lblDetailRoomCaption
            //
            lblDetailRoomCaption.Anchor = AnchorStyles.Left;
            lblDetailRoomCaption.AutoSize = true;
            lblDetailRoomCaption.BackColor = Color.Transparent;
            lblDetailRoomCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblDetailRoomCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDetailRoomCaption.Text = "ROOM";
            lblDetailRoomCaption.Name = "lblDetailRoomCaption";
            lblDetailRoomCaption.TabIndex = 28;
            //
            // lblDetailRoom
            //
            lblDetailRoom.Anchor = AnchorStyles.Left;
            lblDetailRoom.AutoSize = true;
            lblDetailRoom.BackColor = Color.Transparent;
            lblDetailRoom.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblDetailRoom.ForeColor = Color.FromArgb(43, 45, 66);
            lblDetailRoom.Text = "R214";
            lblDetailRoom.Name = "lblDetailRoom";
            lblDetailRoom.TabIndex = 29;
            //
            // pnlDetailsDivider
            //
            pnlDetailsDivider.Dock = DockStyle.Fill;
            pnlDetailsDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlDetailsDivider.Margin = new Padding(0, 0, 0, 0);
            pnlDetailsDivider.Size = new Size(100, 1);
            pnlDetailsDivider.Name = "pnlDetailsDivider";
            pnlDetailsDivider.TabIndex = 30;
            //
            // tblRecordIds
            //
            tblRecordIds.Dock = DockStyle.Fill;
            tblRecordIds.BackColor = Color.Transparent;
            tblRecordIds.Margin = new Padding(0, 0, 0, 0);
            tblRecordIds.ColumnCount = 4;
            tblRecordIds.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tblRecordIds.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRecordIds.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tblRecordIds.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tblRecordIds.RowCount = 1;
            tblRecordIds.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRecordIds.Controls.Add(lblRecordNo, 0, 0);
            tblRecordIds.Controls.Add(lblrecId, 1, 0);
            tblRecordIds.Controls.Add(lblDateCaption, 2, 0);
            tblRecordIds.Controls.Add(lbldate, 3, 0);
            tblRecordIds.Name = "tblRecordIds";
            tblRecordIds.TabIndex = 31;
            //
            // lblRecordNo
            //
            lblRecordNo.Anchor = AnchorStyles.Left;
            lblRecordNo.AutoSize = true;
            lblRecordNo.BackColor = Color.Transparent;
            lblRecordNo.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblRecordNo.ForeColor = Color.FromArgb(102, 106, 126);
            lblRecordNo.Text = "RECORD ID";
            lblRecordNo.Name = "lblRecordNo";
            lblRecordNo.TabIndex = 32;
            //
            // lblrecId
            //
            lblrecId.Anchor = AnchorStyles.Left;
            lblrecId.AutoEllipsis = true;
            lblrecId.BackColor = Color.Transparent;
            lblrecId.Dock = DockStyle.Fill;
            lblrecId.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblrecId.ForeColor = Color.FromArgb(43, 45, 66);
            lblrecId.Text = "3f2a9c1e-7b4d-4e8a-9c15-2d6e0b8f41aa";
            lblrecId.TextAlign = ContentAlignment.MiddleLeft;
            lblrecId.Name = "lblrecId";
            lblrecId.TabIndex = 33;
            //
            // lblDateCaption
            //
            lblDateCaption.Anchor = AnchorStyles.Left;
            lblDateCaption.AutoSize = true;
            lblDateCaption.BackColor = Color.Transparent;
            lblDateCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblDateCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDateCaption.Margin = new Padding(14, 0, 0, 0);
            lblDateCaption.Text = "DATE";
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.TabIndex = 34;
            //
            // lbldate
            //
            lbldate.Anchor = AnchorStyles.Left;
            lbldate.AutoSize = true;
            lbldate.BackColor = Color.Transparent;
            lbldate.Font = new Font("Segoe UI Variable Text", 10.5F);
            lbldate.ForeColor = Color.FromArgb(43, 45, 66);
            lbldate.Text = "03 Nov 2026";
            lbldate.Name = "lbldate";
            lbldate.TabIndex = 35;
            //
            // pnlDiagnoses
            //
            pnlDiagnoses.Dock = DockStyle.Fill;
            pnlDiagnoses.BackColor = Color.Transparent;
            pnlDiagnoses.Margin = new Padding(0, 0, 0, 6);
            pnlDiagnoses.Controls.Add(hostDetailDiagnoses);
            pnlDiagnoses.Controls.Add(lblDiagCaption);
            pnlDiagnoses.Name = "pnlDiagnoses";
            pnlDiagnoses.TabIndex = 36;
            //
            // hostDetailDiagnoses
            //
            hostDetailDiagnoses.Dock = DockStyle.Fill;
            hostDetailDiagnoses.BackColor = Color.Transparent;
            hostDetailDiagnoses.BorderColor = Color.FromArgb(236, 229, 220);
            hostDetailDiagnoses.CardColor = Color.FromArgb(250, 247, 242);
            hostDetailDiagnoses.Margin = new Padding(4, 4, 4, 4);
            hostDetailDiagnoses.Padding = new Padding(14, 10, 10, 10);
            hostDetailDiagnoses.Radius = 11;
            hostDetailDiagnoses.Shadow = false;
            hostDetailDiagnoses.Controls.Add(txtDetailDiagnoses);
            hostDetailDiagnoses.Name = "hostDetailDiagnoses";
            hostDetailDiagnoses.TabIndex = 37;
            //
            // txtDetailDiagnoses
            //
            txtDetailDiagnoses.BackColor = Color.FromArgb(250, 247, 242);
            txtDetailDiagnoses.BorderStyle = BorderStyle.None;
            txtDetailDiagnoses.Dock = DockStyle.Fill;
            txtDetailDiagnoses.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtDetailDiagnoses.ForeColor = Color.FromArgb(43, 45, 66);
            txtDetailDiagnoses.Multiline = true;
            txtDetailDiagnoses.ReadOnly = true;
            txtDetailDiagnoses.Text = "Asthma review. Mild persistent symptoms, no acute episode.";
            txtDetailDiagnoses.Name = "txtDetailDiagnoses";
            txtDetailDiagnoses.TabIndex = 38;
            //
            // lblDiagCaption
            //
            lblDiagCaption.Dock = DockStyle.Top;
            lblDiagCaption.BackColor = Color.Transparent;
            lblDiagCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDiagCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDiagCaption.Size = new Size(100, 22);
            lblDiagCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDiagCaption.Text = "Detailed diagnoses";
            lblDiagCaption.Name = "lblDiagCaption";
            lblDiagCaption.TabIndex = 39;
            //
            // pnlPrescription
            //
            pnlPrescription.Dock = DockStyle.Fill;
            pnlPrescription.BackColor = Color.Transparent;
            pnlPrescription.Margin = new Padding(0, 0, 0, 6);
            pnlPrescription.Controls.Add(hostDetailPrescription);
            pnlPrescription.Controls.Add(lblDetailPresCaption);
            pnlPrescription.Name = "pnlPrescription";
            pnlPrescription.TabIndex = 40;
            //
            // hostDetailPrescription
            //
            hostDetailPrescription.Dock = DockStyle.Fill;
            hostDetailPrescription.BackColor = Color.Transparent;
            hostDetailPrescription.BorderColor = Color.FromArgb(236, 229, 220);
            hostDetailPrescription.CardColor = Color.FromArgb(250, 247, 242);
            hostDetailPrescription.Margin = new Padding(4, 4, 4, 4);
            hostDetailPrescription.Padding = new Padding(14, 10, 10, 10);
            hostDetailPrescription.Radius = 11;
            hostDetailPrescription.Shadow = false;
            hostDetailPrescription.Controls.Add(txtDetailPrescription);
            hostDetailPrescription.Name = "hostDetailPrescription";
            hostDetailPrescription.TabIndex = 41;
            //
            // txtDetailPrescription
            //
            txtDetailPrescription.BackColor = Color.FromArgb(250, 247, 242);
            txtDetailPrescription.BorderStyle = BorderStyle.None;
            txtDetailPrescription.Dock = DockStyle.Fill;
            txtDetailPrescription.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtDetailPrescription.ForeColor = Color.FromArgb(43, 45, 66);
            txtDetailPrescription.Multiline = true;
            txtDetailPrescription.ReadOnly = true;
            txtDetailPrescription.Text = "Salbutamol inhaler, two puffs when needed.";
            txtDetailPrescription.Name = "txtDetailPrescription";
            txtDetailPrescription.TabIndex = 42;
            //
            // lblDetailPresCaption
            //
            lblDetailPresCaption.Dock = DockStyle.Top;
            lblDetailPresCaption.BackColor = Color.Transparent;
            lblDetailPresCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDetailPresCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDetailPresCaption.Size = new Size(100, 22);
            lblDetailPresCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDetailPresCaption.Text = "Prescription";
            lblDetailPresCaption.Name = "lblDetailPresCaption";
            lblDetailPresCaption.TabIndex = 43;
            //
            // pnlNotes
            //
            pnlNotes.Dock = DockStyle.Fill;
            pnlNotes.BackColor = Color.Transparent;
            pnlNotes.Margin = new Padding(0, 0, 0, 6);
            pnlNotes.Controls.Add(hostDetailNotes);
            pnlNotes.Controls.Add(lblDetailNotesCaption);
            pnlNotes.Name = "pnlNotes";
            pnlNotes.TabIndex = 44;
            //
            // hostDetailNotes
            //
            hostDetailNotes.Dock = DockStyle.Fill;
            hostDetailNotes.BackColor = Color.Transparent;
            hostDetailNotes.BorderColor = Color.FromArgb(236, 229, 220);
            hostDetailNotes.CardColor = Color.FromArgb(250, 247, 242);
            hostDetailNotes.Margin = new Padding(4, 4, 4, 4);
            hostDetailNotes.Padding = new Padding(14, 10, 10, 10);
            hostDetailNotes.Radius = 11;
            hostDetailNotes.Shadow = false;
            hostDetailNotes.Controls.Add(txtDetailNotes);
            hostDetailNotes.Name = "hostDetailNotes";
            hostDetailNotes.TabIndex = 45;
            //
            // txtDetailNotes
            //
            txtDetailNotes.BackColor = Color.FromArgb(250, 247, 242);
            txtDetailNotes.BorderStyle = BorderStyle.None;
            txtDetailNotes.Dock = DockStyle.Fill;
            txtDetailNotes.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtDetailNotes.ForeColor = Color.FromArgb(43, 45, 66);
            txtDetailNotes.Multiline = true;
            txtDetailNotes.ReadOnly = true;
            txtDetailNotes.Text = "Review again in six weeks. Keep the inhaler close and avoid known triggers.";
            txtDetailNotes.Name = "txtDetailNotes";
            txtDetailNotes.TabIndex = 46;
            //
            // lblDetailNotesCaption
            //
            lblDetailNotesCaption.Dock = DockStyle.Top;
            lblDetailNotesCaption.BackColor = Color.Transparent;
            lblDetailNotesCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDetailNotesCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDetailNotesCaption.Size = new Size(100, 22);
            lblDetailNotesCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDetailNotesCaption.Text = "Detailed notes";
            lblDetailNotesCaption.Name = "lblDetailNotesCaption";
            lblDetailNotesCaption.TabIndex = 47;
            //
            // pnlAttachments
            //
            pnlAttachments.Dock = DockStyle.Fill;
            pnlAttachments.BackColor = Color.Transparent;
            pnlAttachments.Margin = new Padding(0, 0, 0, 0);
            pnlAttachments.Controls.Add(hostAttachments);
            pnlAttachments.Controls.Add(lblDetailAttachmentsCaption);
            pnlAttachments.Name = "pnlAttachments";
            pnlAttachments.TabIndex = 48;
            //
            // hostAttachments
            //
            hostAttachments.Dock = DockStyle.Fill;
            hostAttachments.BackColor = Color.Transparent;
            hostAttachments.BorderColor = Color.FromArgb(236, 229, 220);
            hostAttachments.CardColor = Color.White;
            hostAttachments.Margin = new Padding(0, 0, 0, 0);
            hostAttachments.Radius = 11;
            hostAttachments.Shadow = false;
            hostAttachments.Padding = new Padding(6, 6, 6, 6);
            hostAttachments.Controls.Add(lvDetailAttachments);
            hostAttachments.Name = "hostAttachments";
            hostAttachments.TabIndex = 49;
            //
            // lvDetailAttachments
            //
            lvDetailAttachments.Columns.AddRange(new ColumnHeader[] { colAttachName, colAttachFormat, colAttachSize, colAttachDescription });
            lvDetailAttachments.Dock = DockStyle.Fill;
            lvDetailAttachments.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvDetailAttachments.FullRowSelect = true;
            lvDetailAttachments.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvDetailAttachments.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2 });
            lvDetailAttachments.UseCompatibleStateImageBehavior = false;
            lvDetailAttachments.View = View.Details;
            lvDetailAttachments.Name = "lvDetailAttachments";
            lvDetailAttachments.TabIndex = 50;
            //
            // lblDetailAttachmentsCaption
            //
            lblDetailAttachmentsCaption.Dock = DockStyle.Top;
            lblDetailAttachmentsCaption.BackColor = Color.Transparent;
            lblDetailAttachmentsCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDetailAttachmentsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDetailAttachmentsCaption.Size = new Size(100, 22);
            lblDetailAttachmentsCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDetailAttachmentsCaption.Text = "Attachments";
            lblDetailAttachmentsCaption.Name = "lblDetailAttachmentsCaption";
            lblDetailAttachmentsCaption.TabIndex = 51;
            //
            // colAttachName
            //
            colAttachName.Text = "Name";
            colAttachName.Width = 200;
            //
            // colAttachFormat
            //
            colAttachFormat.Text = "Format";
            colAttachFormat.Width = 96;
            //
            // colAttachSize
            //
            colAttachSize.Text = "Size";
            colAttachSize.Width = 96;
            //
            // colAttachDescription
            //
            colAttachDescription.Text = "Description";
            colAttachDescription.Width = 200;
            //
            // MedicalRecordListView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "MedicalRecordListView";
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            tblRecordsCol.ResumeLayout(false);
            cardSearch.ResumeLayout(false);
            tblSearch.ResumeLayout(false);
            flowRecords.ResumeLayout(false);
            pnlDetails.ResumeLayout(false);
            tblDetails.ResumeLayout(false);
            tblDoctorRow.ResumeLayout(false);
            tblDoctorInfo.ResumeLayout(false);
            tblRecordIds.ResumeLayout(false);
            pnlDiagnoses.ResumeLayout(false);
            hostDetailDiagnoses.ResumeLayout(false);
            pnlPrescription.ResumeLayout(false);
            hostDetailPrescription.ResumeLayout(false);
            pnlNotes.ResumeLayout(false);
            hostDetailNotes.ResumeLayout(false);
            pnlAttachments.ResumeLayout(false);
            hostAttachments.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            tblBody.PerformLayout();
            tblRecordsCol.PerformLayout();
            cardSearch.PerformLayout();
            tblSearch.PerformLayout();
            flowRecords.PerformLayout();
            pnlDetails.PerformLayout();
            tblDetails.PerformLayout();
            tblDoctorRow.PerformLayout();
            tblDoctorInfo.PerformLayout();
            tblRecordIds.PerformLayout();
            pnlDiagnoses.PerformLayout();
            hostDetailDiagnoses.PerformLayout();
            pnlPrescription.PerformLayout();
            hostDetailPrescription.PerformLayout();
            pnlNotes.PerformLayout();
            hostDetailNotes.PerformLayout();
            pnlAttachments.PerformLayout();
            hostAttachments.PerformLayout();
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
        private TableLayoutPanel tblRecordsCol;
        private Label lblSearchCaption;
        private CardPanel cardSearch;
        private TableLayoutPanel tblSearch;
        private Label lblSearch;
        private RoundedInput txtSearch;
        private FlowLayoutPanel flowRecords;
        private RecordCardView recordCardView1;
        private RecordCardView recordCardView2;
        private RecordCardView recordCardView3;
        private RecordCardView recordCardView4;
        private CardPanel pnlDetails;
        private TableLayoutPanel tblDetails;
        private Label lblDetailsCaption;
        private TableLayoutPanel tblDoctorRow;
        private RoundPicture picDetailDoctor;
        private TableLayoutPanel tblDoctorInfo;
        private Label lblDetailNameCaption;
        private Label lblDetailName;
        private Label lblDetailProfessionCaption;
        private Label lblDetailProfession;
        private Label lblDetailRoomCaption;
        private Label lblDetailRoom;
        private Panel pnlDetailsDivider;
        private TableLayoutPanel tblRecordIds;
        private Label lblRecordNo;
        private Label lblrecId;
        private Label lblDateCaption;
        private Label lbldate;
        private Panel pnlDiagnoses;
        private CardPanel hostDetailDiagnoses;
        private TextBox txtDetailDiagnoses;
        private Label lblDiagCaption;
        private Panel pnlPrescription;
        private CardPanel hostDetailPrescription;
        private TextBox txtDetailPrescription;
        private Label lblDetailPresCaption;
        private Panel pnlNotes;
        private CardPanel hostDetailNotes;
        private TextBox txtDetailNotes;
        private Label lblDetailNotesCaption;
        private Panel pnlAttachments;
        private CardPanel hostAttachments;
        private ListView lvDetailAttachments;
        private Label lblDetailAttachmentsCaption;
        private ColumnHeader colAttachName;
        private ColumnHeader colAttachFormat;
        private ColumnHeader colAttachSize;
        private ColumnHeader colAttachDescription;
    }
}
