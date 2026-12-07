namespace Haimen_Hospital_System
{
    partial class PatientRecordView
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
            ListViewItem listViewItem7 = new ListViewItem(new string[] { "Spirometry", "PDF", "27 KB", "Lung test" }, -1);
            ListViewItem listViewItem8 = new ListViewItem(new string[] { "Peak flow chart", "PDF", "22 KB", "Daily log" }, -1);
            tblRoot = new TableLayoutPanel();
            tblHeader = new TableLayoutPanel();
            flowHeader = new FlowLayoutPanel();
            lblPageTitle = new Label();
            lblPageSub = new Label();
            pnldivider = new Panel();
            identityBlockPatient = new IdentityBlockView();
            tblBody = new TableLayoutPanel();
            tblRecordsCol = new TableLayoutPanel();
            lblRecordsCaption = new Label();
            flowRecords = new FlowLayoutPanel();
            recordCardSample1 = new RecordCardView();
            recordCardSample3 = new RecordCardView();
            recordCardSample2 = new RecordCardView();
            pnlRecordEdit = new CardPanel();
            tblEdit = new TableLayoutPanel();
            lblEditCaption = new Label();
            tblEditGrid = new TableLayoutPanel();
            pnlEditDiagnoses = new Panel();
            hostEditDiagnoses = new CardPanel();
            txtEditDiagnoses = new TextBox();
            lblEditDiagnosesCaption = new Label();
            pnlEditNotes = new Panel();
            hostEditNotes = new CardPanel();
            txtEditNotes = new TextBox();
            lblEditNotesCaption = new Label();
            pnlEditPrescription = new Panel();
            hostEditPrescription = new CardPanel();
            txtEditPrescription = new TextBox();
            lblEditPrescriptionCaption = new Label();
            pnlEditAttachments = new Panel();
            hostEditAttachments = new CardPanel();
            lvEditAttachments = new ListView();
            lblEditAttachmentsCaption = new Label();
            flowEditButtons = new FlowLayoutPanel();
            btnSaveRecord = new ModernButton();
            btnAttachFiles = new ModernButton();
            btnRemoveAttachment = new ModernButton();
            colEditName = new ColumnHeader();
            colEditFormat = new ColumnHeader();
            colEditSize = new ColumnHeader();
            colEditDescription = new ColumnHeader();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            tblBody.SuspendLayout();
            tblRecordsCol.SuspendLayout();
            flowRecords.SuspendLayout();
            pnlRecordEdit.SuspendLayout();
            tblEdit.SuspendLayout();
            tblEditGrid.SuspendLayout();
            pnlEditDiagnoses.SuspendLayout();
            hostEditDiagnoses.SuspendLayout();
            pnlEditNotes.SuspendLayout();
            hostEditNotes.SuspendLayout();
            pnlEditPrescription.SuspendLayout();
            hostEditPrescription.SuspendLayout();
            pnlEditAttachments.SuspendLayout();
            hostEditAttachments.SuspendLayout();
            flowEditButtons.SuspendLayout();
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
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 202F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(identityBlockPatient, 0, 2);
            tblRoot.Controls.Add(tblBody, 0, 3);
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
            lblPageTitle.Text = "Patient medical record";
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
            lblPageSub.Text = "Review this patient's records and update the selected one.";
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
            // identityBlockPatient
            //
            identityBlockPatient.Dock = DockStyle.Fill;
            identityBlockPatient.Margin = new Padding(0, 8, 0, 0);
            identityBlockPatient.Size = new Size(980, 190);
            identityBlockPatient.Name = "identityBlockPatient";
            identityBlockPatient.UserImage = Properties.Resources.Gemini_Generated_Image_5o38gp5o38gp5o38;
            identityBlockPatient.TabIndex = 6;
            //
            // tblBody
            //
            tblBody.Dock = DockStyle.Fill;
            tblBody.BackColor = Color.Transparent;
            tblBody.Margin = new Padding(0, 4, 0, 0);
            tblBody.ColumnCount = 2;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBody.Controls.Add(tblRecordsCol, 0, 0);
            tblBody.Controls.Add(pnlRecordEdit, 1, 0);
            tblBody.Name = "tblBody";
            tblBody.TabIndex = 7;
            //
            // tblRecordsCol
            //
            tblRecordsCol.Dock = DockStyle.Fill;
            tblRecordsCol.BackColor = Color.Transparent;
            tblRecordsCol.Margin = new Padding(0, 0, 8, 0);
            tblRecordsCol.ColumnCount = 1;
            tblRecordsCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRecordsCol.RowCount = 2;
            tblRecordsCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblRecordsCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRecordsCol.Controls.Add(lblRecordsCaption, 0, 0);
            tblRecordsCol.Controls.Add(flowRecords, 0, 1);
            tblRecordsCol.Name = "tblRecordsCol";
            tblRecordsCol.TabIndex = 8;
            //
            // lblRecordsCaption
            //
            lblRecordsCaption.Anchor = AnchorStyles.Left;
            lblRecordsCaption.AutoSize = true;
            lblRecordsCaption.BackColor = Color.Transparent;
            lblRecordsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRecordsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRecordsCaption.Margin = new Padding(2, 0, 0, 8);
            lblRecordsCaption.Text = "Records";
            lblRecordsCaption.Name = "lblRecordsCaption";
            lblRecordsCaption.TabIndex = 9;
            //
            // flowRecords
            //
            flowRecords.Dock = DockStyle.Fill;
            flowRecords.BackColor = Color.Transparent;
            flowRecords.AutoScroll = true;
            flowRecords.FlowDirection = FlowDirection.TopDown;
            flowRecords.Margin = new Padding(0, 4, 0, 0);
            flowRecords.WrapContents = false;
            flowRecords.Controls.Add(recordCardSample1);
            flowRecords.Controls.Add(recordCardSample3);
            flowRecords.Controls.Add(recordCardSample2);
            flowRecords.Name = "flowRecords";
            flowRecords.TabIndex = 10;
            //
            // recordCardSample1
            //
            recordCardSample1.Margin = new Padding(0, 0, 0, 4);
            recordCardSample1.Size = new Size(478, 132);
            recordCardSample1.Name = "recordCardSample1";
            recordCardSample1.TabIndex = 11;
            //
            // recordCardSample3
            //
            recordCardSample3.Margin = new Padding(0, 0, 0, 4);
            recordCardSample3.Size = new Size(478, 132);
            recordCardSample3.Name = "recordCardSample3";
            recordCardSample3.TabIndex = 12;
            //
            // recordCardSample2
            //
            recordCardSample2.Margin = new Padding(0, 0, 0, 4);
            recordCardSample2.Size = new Size(478, 132);
            recordCardSample2.Name = "recordCardSample2";
            recordCardSample2.TabIndex = 13;
            //
            // pnlRecordEdit
            //
            pnlRecordEdit.Dock = DockStyle.Fill;
            pnlRecordEdit.BackColor = Color.Transparent;
            pnlRecordEdit.Margin = new Padding(0, 0, 0, 0);
            pnlRecordEdit.Padding = new Padding(22, 16, 22, 14);
            pnlRecordEdit.Controls.Add(tblEdit);
            pnlRecordEdit.Name = "pnlRecordEdit";
            pnlRecordEdit.TabIndex = 14;
            //
            // tblEdit
            //
            tblEdit.Dock = DockStyle.Fill;
            tblEdit.BackColor = Color.Transparent;
            tblEdit.Margin = new Padding(0, 0, 0, 0);
            tblEdit.ColumnCount = 1;
            tblEdit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblEdit.RowCount = 3;
            tblEdit.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblEdit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblEdit.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblEdit.Controls.Add(lblEditCaption, 0, 0);
            tblEdit.Controls.Add(tblEditGrid, 0, 1);
            tblEdit.Controls.Add(flowEditButtons, 0, 2);
            tblEdit.Name = "tblEdit";
            tblEdit.TabIndex = 15;
            //
            // lblEditCaption
            //
            lblEditCaption.Anchor = AnchorStyles.Left;
            lblEditCaption.AutoSize = true;
            lblEditCaption.BackColor = Color.Transparent;
            lblEditCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblEditCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblEditCaption.Margin = new Padding(0, 0, 0, 8);
            lblEditCaption.Text = "Update record";
            lblEditCaption.Name = "lblEditCaption";
            lblEditCaption.TabIndex = 16;
            //
            // tblEditGrid
            //
            tblEditGrid.Dock = DockStyle.Fill;
            tblEditGrid.BackColor = Color.Transparent;
            tblEditGrid.Margin = new Padding(0, 0, 0, 0);
            tblEditGrid.ColumnCount = 2;
            tblEditGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblEditGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblEditGrid.RowCount = 2;
            tblEditGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblEditGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblEditGrid.Controls.Add(pnlEditDiagnoses, 0, 0);
            tblEditGrid.Controls.Add(pnlEditNotes, 1, 0);
            tblEditGrid.Controls.Add(pnlEditPrescription, 0, 1);
            tblEditGrid.Controls.Add(pnlEditAttachments, 1, 1);
            tblEditGrid.Name = "tblEditGrid";
            tblEditGrid.TabIndex = 17;
            //
            // pnlEditDiagnoses
            //
            pnlEditDiagnoses.Dock = DockStyle.Fill;
            pnlEditDiagnoses.BackColor = Color.Transparent;
            pnlEditDiagnoses.Margin = new Padding(0, 0, 10, 8);
            pnlEditDiagnoses.Controls.Add(hostEditDiagnoses);
            pnlEditDiagnoses.Controls.Add(lblEditDiagnosesCaption);
            pnlEditDiagnoses.Name = "pnlEditDiagnoses";
            pnlEditDiagnoses.TabIndex = 18;
            //
            // hostEditDiagnoses
            //
            hostEditDiagnoses.Dock = DockStyle.Fill;
            hostEditDiagnoses.BackColor = Color.Transparent;
            hostEditDiagnoses.BorderColor = Color.FromArgb(236, 229, 220);
            hostEditDiagnoses.CardColor = Color.FromArgb(250, 247, 242);
            hostEditDiagnoses.Margin = new Padding(4, 4, 4, 4);
            hostEditDiagnoses.Padding = new Padding(14, 10, 10, 10);
            hostEditDiagnoses.Radius = 11;
            hostEditDiagnoses.Shadow = false;
            hostEditDiagnoses.Controls.Add(txtEditDiagnoses);
            hostEditDiagnoses.Name = "hostEditDiagnoses";
            hostEditDiagnoses.TabIndex = 19;
            //
            // txtEditDiagnoses
            //
            txtEditDiagnoses.BackColor = Color.FromArgb(250, 247, 242);
            txtEditDiagnoses.BorderStyle = BorderStyle.None;
            txtEditDiagnoses.Dock = DockStyle.Fill;
            txtEditDiagnoses.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtEditDiagnoses.ForeColor = Color.FromArgb(43, 45, 66);
            txtEditDiagnoses.Multiline = true;
            txtEditDiagnoses.PlaceholderText = "Update the diagnoses.";
            txtEditDiagnoses.Text = "Asthma review. Mild persistent symptoms, no acute episode.";
            txtEditDiagnoses.Name = "txtEditDiagnoses";
            txtEditDiagnoses.TabIndex = 20;
            //
            // lblEditDiagnosesCaption
            //
            lblEditDiagnosesCaption.Dock = DockStyle.Top;
            lblEditDiagnosesCaption.BackColor = Color.Transparent;
            lblEditDiagnosesCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblEditDiagnosesCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblEditDiagnosesCaption.Size = new Size(100, 22);
            lblEditDiagnosesCaption.TextAlign = ContentAlignment.BottomLeft;
            lblEditDiagnosesCaption.Text = "Edit diagnoses";
            lblEditDiagnosesCaption.Name = "lblEditDiagnosesCaption";
            lblEditDiagnosesCaption.TabIndex = 21;
            //
            // pnlEditNotes
            //
            pnlEditNotes.Dock = DockStyle.Fill;
            pnlEditNotes.BackColor = Color.Transparent;
            pnlEditNotes.Margin = new Padding(0, 0, 0, 8);
            pnlEditNotes.Controls.Add(hostEditNotes);
            pnlEditNotes.Controls.Add(lblEditNotesCaption);
            pnlEditNotes.Name = "pnlEditNotes";
            pnlEditNotes.TabIndex = 22;
            //
            // hostEditNotes
            //
            hostEditNotes.Dock = DockStyle.Fill;
            hostEditNotes.BackColor = Color.Transparent;
            hostEditNotes.BorderColor = Color.FromArgb(236, 229, 220);
            hostEditNotes.CardColor = Color.FromArgb(250, 247, 242);
            hostEditNotes.Margin = new Padding(4, 4, 4, 4);
            hostEditNotes.Padding = new Padding(14, 10, 10, 10);
            hostEditNotes.Radius = 11;
            hostEditNotes.Shadow = false;
            hostEditNotes.Controls.Add(txtEditNotes);
            hostEditNotes.Name = "hostEditNotes";
            hostEditNotes.TabIndex = 23;
            //
            // txtEditNotes
            //
            txtEditNotes.BackColor = Color.FromArgb(250, 247, 242);
            txtEditNotes.BorderStyle = BorderStyle.None;
            txtEditNotes.Dock = DockStyle.Fill;
            txtEditNotes.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtEditNotes.ForeColor = Color.FromArgb(43, 45, 66);
            txtEditNotes.Multiline = true;
            txtEditNotes.PlaceholderText = "Add or change notes.";
            txtEditNotes.Text = "Review again in six weeks. Keep the inhaler close and avoid known triggers.";
            txtEditNotes.Name = "txtEditNotes";
            txtEditNotes.TabIndex = 24;
            //
            // lblEditNotesCaption
            //
            lblEditNotesCaption.Dock = DockStyle.Top;
            lblEditNotesCaption.BackColor = Color.Transparent;
            lblEditNotesCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblEditNotesCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblEditNotesCaption.Size = new Size(100, 22);
            lblEditNotesCaption.TextAlign = ContentAlignment.BottomLeft;
            lblEditNotesCaption.Text = "Edit notes";
            lblEditNotesCaption.Name = "lblEditNotesCaption";
            lblEditNotesCaption.TabIndex = 25;
            //
            // pnlEditPrescription
            //
            pnlEditPrescription.Dock = DockStyle.Fill;
            pnlEditPrescription.BackColor = Color.Transparent;
            pnlEditPrescription.Margin = new Padding(0, 0, 10, 8);
            pnlEditPrescription.Controls.Add(hostEditPrescription);
            pnlEditPrescription.Controls.Add(lblEditPrescriptionCaption);
            pnlEditPrescription.Name = "pnlEditPrescription";
            pnlEditPrescription.TabIndex = 26;
            //
            // hostEditPrescription
            //
            hostEditPrescription.Dock = DockStyle.Fill;
            hostEditPrescription.BackColor = Color.Transparent;
            hostEditPrescription.BorderColor = Color.FromArgb(236, 229, 220);
            hostEditPrescription.CardColor = Color.FromArgb(250, 247, 242);
            hostEditPrescription.Margin = new Padding(4, 4, 4, 4);
            hostEditPrescription.Padding = new Padding(14, 10, 10, 10);
            hostEditPrescription.Radius = 11;
            hostEditPrescription.Shadow = false;
            hostEditPrescription.Controls.Add(txtEditPrescription);
            hostEditPrescription.Name = "hostEditPrescription";
            hostEditPrescription.TabIndex = 27;
            //
            // txtEditPrescription
            //
            txtEditPrescription.BackColor = Color.FromArgb(250, 247, 242);
            txtEditPrescription.BorderStyle = BorderStyle.None;
            txtEditPrescription.Dock = DockStyle.Fill;
            txtEditPrescription.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtEditPrescription.ForeColor = Color.FromArgb(43, 45, 66);
            txtEditPrescription.Multiline = true;
            txtEditPrescription.PlaceholderText = "Update the prescription.";
            txtEditPrescription.Text = "Salbutamol inhaler, two puffs when needed.";
            txtEditPrescription.Name = "txtEditPrescription";
            txtEditPrescription.TabIndex = 28;
            //
            // lblEditPrescriptionCaption
            //
            lblEditPrescriptionCaption.Dock = DockStyle.Top;
            lblEditPrescriptionCaption.BackColor = Color.Transparent;
            lblEditPrescriptionCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblEditPrescriptionCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblEditPrescriptionCaption.Size = new Size(100, 22);
            lblEditPrescriptionCaption.TextAlign = ContentAlignment.BottomLeft;
            lblEditPrescriptionCaption.Text = "Edit prescription";
            lblEditPrescriptionCaption.Name = "lblEditPrescriptionCaption";
            lblEditPrescriptionCaption.TabIndex = 29;
            //
            // pnlEditAttachments
            //
            pnlEditAttachments.Dock = DockStyle.Fill;
            pnlEditAttachments.BackColor = Color.Transparent;
            pnlEditAttachments.Margin = new Padding(0, 0, 0, 8);
            pnlEditAttachments.Controls.Add(hostEditAttachments);
            pnlEditAttachments.Controls.Add(lblEditAttachmentsCaption);
            pnlEditAttachments.Name = "pnlEditAttachments";
            pnlEditAttachments.TabIndex = 30;
            //
            // hostEditAttachments
            //
            hostEditAttachments.Dock = DockStyle.Fill;
            hostEditAttachments.BackColor = Color.Transparent;
            hostEditAttachments.BorderColor = Color.FromArgb(236, 229, 220);
            hostEditAttachments.CardColor = Color.White;
            hostEditAttachments.Margin = new Padding(0, 0, 0, 0);
            hostEditAttachments.Radius = 11;
            hostEditAttachments.Shadow = false;
            hostEditAttachments.Padding = new Padding(6, 6, 6, 6);
            hostEditAttachments.Controls.Add(lvEditAttachments);
            hostEditAttachments.Name = "hostEditAttachments";
            hostEditAttachments.TabIndex = 31;
            //
            // lvEditAttachments
            //
            lvEditAttachments.Columns.AddRange(new ColumnHeader[] { colEditName, colEditFormat, colEditSize, colEditDescription });
            lvEditAttachments.Dock = DockStyle.Fill;
            lvEditAttachments.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvEditAttachments.FullRowSelect = true;
            lvEditAttachments.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvEditAttachments.Items.AddRange(new ListViewItem[] { listViewItem7, listViewItem8 });
            lvEditAttachments.UseCompatibleStateImageBehavior = false;
            lvEditAttachments.View = View.Details;
            lvEditAttachments.Name = "lvEditAttachments";
            lvEditAttachments.TabIndex = 32;
            //
            // lblEditAttachmentsCaption
            //
            lblEditAttachmentsCaption.Dock = DockStyle.Top;
            lblEditAttachmentsCaption.BackColor = Color.Transparent;
            lblEditAttachmentsCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblEditAttachmentsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblEditAttachmentsCaption.Size = new Size(100, 22);
            lblEditAttachmentsCaption.TextAlign = ContentAlignment.BottomLeft;
            lblEditAttachmentsCaption.Text = "Edit attachments";
            lblEditAttachmentsCaption.Name = "lblEditAttachmentsCaption";
            lblEditAttachmentsCaption.TabIndex = 33;
            //
            // flowEditButtons
            //
            flowEditButtons.Dock = DockStyle.Fill;
            flowEditButtons.BackColor = Color.Transparent;
            flowEditButtons.FlowDirection = FlowDirection.RightToLeft;
            flowEditButtons.Margin = new Padding(0, 0, 0, 0);
            flowEditButtons.WrapContents = false;
            flowEditButtons.Controls.Add(btnSaveRecord);
            flowEditButtons.Controls.Add(btnAttachFiles);
            flowEditButtons.Controls.Add(btnRemoveAttachment);
            flowEditButtons.Name = "flowEditButtons";
            flowEditButtons.TabIndex = 34;
            //
            // btnSaveRecord
            //
            btnSaveRecord.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnSaveRecord.Margin = new Padding(8, 4, 0, 0);
            btnSaveRecord.Size = new Size(140, 44);
            btnSaveRecord.Text = "Save record";
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.TabIndex = 35;
            //
            // btnAttachFiles
            //
            btnAttachFiles.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnAttachFiles.Margin = new Padding(8, 4, 0, 0);
            btnAttachFiles.Size = new Size(112, 44);
            btnAttachFiles.Text = "Attach";
            btnAttachFiles.Variant = ButtonVariant.Soft;
            btnAttachFiles.Name = "btnAttachFiles";
            btnAttachFiles.TabIndex = 36;
            //
            // btnRemoveAttachment
            //
            btnRemoveAttachment.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRemoveAttachment.Margin = new Padding(8, 4, 0, 0);
            btnRemoveAttachment.Size = new Size(112, 44);
            btnRemoveAttachment.Text = "Remove";
            btnRemoveAttachment.Variant = ButtonVariant.Danger;
            btnRemoveAttachment.Name = "btnRemoveAttachment";
            btnRemoveAttachment.TabIndex = 37;
            //
            // colEditName
            //
            colEditName.Text = "Name";
            colEditName.Width = 150;
            //
            // colEditFormat
            //
            colEditFormat.Text = "Format";
            colEditFormat.Width = 70;
            //
            // colEditSize
            //
            colEditSize.Text = "Size";
            colEditSize.Width = 80;
            //
            // colEditDescription
            //
            colEditDescription.Text = "Description";
            colEditDescription.Width = 120;
            //
            // PatientRecordView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "PatientRecordView";
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            tblRecordsCol.ResumeLayout(false);
            flowRecords.ResumeLayout(false);
            pnlRecordEdit.ResumeLayout(false);
            tblEdit.ResumeLayout(false);
            tblEditGrid.ResumeLayout(false);
            pnlEditDiagnoses.ResumeLayout(false);
            hostEditDiagnoses.ResumeLayout(false);
            pnlEditNotes.ResumeLayout(false);
            hostEditNotes.ResumeLayout(false);
            pnlEditPrescription.ResumeLayout(false);
            hostEditPrescription.ResumeLayout(false);
            pnlEditAttachments.ResumeLayout(false);
            hostEditAttachments.ResumeLayout(false);
            flowEditButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            tblBody.PerformLayout();
            tblRecordsCol.PerformLayout();
            flowRecords.PerformLayout();
            pnlRecordEdit.PerformLayout();
            tblEdit.PerformLayout();
            tblEditGrid.PerformLayout();
            pnlEditDiagnoses.PerformLayout();
            hostEditDiagnoses.PerformLayout();
            pnlEditNotes.PerformLayout();
            hostEditNotes.PerformLayout();
            pnlEditPrescription.PerformLayout();
            hostEditPrescription.PerformLayout();
            pnlEditAttachments.PerformLayout();
            hostEditAttachments.PerformLayout();
            flowEditButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtEditDiagnoses, ErrorIconAlignment.TopRight);
            errorProvider.SetIconPadding(txtEditDiagnoses, -20);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblHeader;
        private FlowLayoutPanel flowHeader;
        private Label lblPageTitle;
        private Label lblPageSub;
        private Panel pnldivider;
        private IdentityBlockView identityBlockPatient;
        private TableLayoutPanel tblBody;
        private TableLayoutPanel tblRecordsCol;
        private Label lblRecordsCaption;
        private FlowLayoutPanel flowRecords;
        private RecordCardView recordCardSample1;
        private RecordCardView recordCardSample3;
        private RecordCardView recordCardSample2;
        private CardPanel pnlRecordEdit;
        private TableLayoutPanel tblEdit;
        private Label lblEditCaption;
        private TableLayoutPanel tblEditGrid;
        private Panel pnlEditDiagnoses;
        private CardPanel hostEditDiagnoses;
        private TextBox txtEditDiagnoses;
        private Label lblEditDiagnosesCaption;
        private Panel pnlEditNotes;
        private CardPanel hostEditNotes;
        private TextBox txtEditNotes;
        private Label lblEditNotesCaption;
        private Panel pnlEditPrescription;
        private CardPanel hostEditPrescription;
        private TextBox txtEditPrescription;
        private Label lblEditPrescriptionCaption;
        private Panel pnlEditAttachments;
        private CardPanel hostEditAttachments;
        private ListView lvEditAttachments;
        private Label lblEditAttachmentsCaption;
        private FlowLayoutPanel flowEditButtons;
        private ModernButton btnSaveRecord;
        private ModernButton btnAttachFiles;
        private ModernButton btnRemoveAttachment;
        private ColumnHeader colEditName;
        private ColumnHeader colEditFormat;
        private ColumnHeader colEditSize;
        private ColumnHeader colEditDescription;
        private ErrorProvider errorProvider;
    }
}
