namespace Haimen_Hospital_System
{
    partial class RecordCardView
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
            cardRoot = new CardPanel();
            btnChooseRecord = new ModernButton();
            tblRecDetails = new TableLayoutPanel();
            lblRecordNo = new Label();
            lblrecId = new Label();
            lblDiagCaption = new Label();
            lbldiagnoses = new Label();
            lblPresCaption = new Label();
            lblpers = new Label();
            lblDateCaption = new Label();
            lbldate = new Label();
            lblDoctorIdCaption = new Label();
            lblDoctorId = new Label();
            pnlRecIcon = new CardPanel();
            picFolderIcon = new PictureBox();
            cardRoot.SuspendLayout();
            tblRecDetails.SuspendLayout();
            pnlRecIcon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFolderIcon).BeginInit();
            SuspendLayout();
            //
            // cardRoot
            //
            cardRoot.BackColor = Color.White;
            cardRoot.Controls.Add(btnChooseRecord);
            cardRoot.Controls.Add(tblRecDetails);
            cardRoot.Controls.Add(pnlRecIcon);
            cardRoot.Dock = DockStyle.Fill;
            cardRoot.HoverLift = true;
            cardRoot.Location = new Point(0, 0);
            cardRoot.Name = "cardRoot";
            cardRoot.Size = new Size(478, 132);
            cardRoot.TabIndex = 0;
            //
            // btnChooseRecord
            //
            btnChooseRecord.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChooseRecord.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btnChooseRecord.Location = new Point(372, 45);
            btnChooseRecord.Name = "btnChooseRecord";
            btnChooseRecord.Size = new Size(82, 34);
            btnChooseRecord.TabIndex = 2;
            btnChooseRecord.Text = "Select";
            btnChooseRecord.Variant = ButtonVariant.Soft;
            //
            // tblRecDetails
            //
            tblRecDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblRecDetails.BackColor = Color.Transparent;
            tblRecDetails.ColumnCount = 2;
            tblRecDetails.ColumnStyles.Add(new ColumnStyle());
            tblRecDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRecDetails.Controls.Add(lblRecordNo, 0, 0);
            tblRecDetails.Controls.Add(lblrecId, 1, 0);
            tblRecDetails.Controls.Add(lblDiagCaption, 0, 1);
            tblRecDetails.Controls.Add(lbldiagnoses, 1, 1);
            tblRecDetails.Controls.Add(lblPresCaption, 0, 2);
            tblRecDetails.Controls.Add(lblpers, 1, 2);
            tblRecDetails.Controls.Add(lblDateCaption, 0, 3);
            tblRecDetails.Controls.Add(lbldate, 1, 3);
            tblRecDetails.Controls.Add(lblDoctorIdCaption, 0, 4);
            tblRecDetails.Controls.Add(lblDoctorId, 1, 4);
            tblRecDetails.Location = new Point(90, 14);
            tblRecDetails.Margin = new Padding(0);
            tblRecDetails.Name = "tblRecDetails";
            tblRecDetails.RowCount = 5;
            tblRecDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblRecDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblRecDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblRecDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblRecDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblRecDetails.Size = new Size(268, 100);
            tblRecDetails.TabIndex = 1;
            //
            // lblRecordNo
            //
            lblRecordNo.Anchor = AnchorStyles.Left;
            lblRecordNo.AutoSize = true;
            lblRecordNo.BackColor = Color.Transparent;
            lblRecordNo.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblRecordNo.ForeColor = Color.FromArgb(102, 106, 126);
            lblRecordNo.Location = new Point(0, 3);
            lblRecordNo.Margin = new Padding(0, 0, 12, 0);
            lblRecordNo.Name = "lblRecordNo";
            lblRecordNo.Size = new Size(58, 16);
            lblRecordNo.TabIndex = 0;
            lblRecordNo.Text = "Record ID";
            //
            // lblrecId
            //
            lblrecId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblrecId.AutoEllipsis = true;
            lblrecId.BackColor = Color.Transparent;
            lblrecId.Font = new Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold);
            lblrecId.ForeColor = Color.FromArgb(43, 45, 66);
            lblrecId.Location = new Point(82, 2);
            lblrecId.Margin = new Padding(0);
            lblrecId.Name = "lblrecId";
            lblrecId.Size = new Size(186, 18);
            lblrecId.TabIndex = 1;
            lblrecId.Text = "3f2a9c1e-7b4d-4e8a-9c15-2d6e0b8f41aa";
            //
            // lblDiagCaption
            //
            lblDiagCaption.Anchor = AnchorStyles.Left;
            lblDiagCaption.AutoSize = true;
            lblDiagCaption.BackColor = Color.Transparent;
            lblDiagCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDiagCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDiagCaption.Location = new Point(0, 25);
            lblDiagCaption.Margin = new Padding(0, 0, 12, 0);
            lblDiagCaption.Name = "lblDiagCaption";
            lblDiagCaption.Size = new Size(63, 16);
            lblDiagCaption.TabIndex = 2;
            lblDiagCaption.Text = "Diagnoses";
            //
            // lbldiagnoses
            //
            lbldiagnoses.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbldiagnoses.AutoEllipsis = true;
            lbldiagnoses.BackColor = Color.Transparent;
            lbldiagnoses.Font = new Font("Segoe UI Variable Text", 9.75F);
            lbldiagnoses.ForeColor = Color.FromArgb(43, 45, 66);
            lbldiagnoses.Location = new Point(82, 24);
            lbldiagnoses.Margin = new Padding(0);
            lbldiagnoses.Name = "lbldiagnoses";
            lbldiagnoses.Size = new Size(186, 18);
            lbldiagnoses.TabIndex = 3;
            lbldiagnoses.Text = "Asthma review";
            //
            // lblPresCaption
            //
            lblPresCaption.Anchor = AnchorStyles.Left;
            lblPresCaption.AutoSize = true;
            lblPresCaption.BackColor = Color.Transparent;
            lblPresCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblPresCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblPresCaption.Location = new Point(0, 47);
            lblPresCaption.Margin = new Padding(0, 0, 12, 0);
            lblPresCaption.Name = "lblPresCaption";
            lblPresCaption.Size = new Size(68, 16);
            lblPresCaption.TabIndex = 4;
            lblPresCaption.Text = "Prescription";
            //
            // lblpers
            //
            lblpers.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblpers.AutoEllipsis = true;
            lblpers.BackColor = Color.Transparent;
            lblpers.Font = new Font("Segoe UI Variable Text", 9.75F);
            lblpers.ForeColor = Color.FromArgb(43, 45, 66);
            lblpers.Location = new Point(82, 46);
            lblpers.Margin = new Padding(0);
            lblpers.Name = "lblpers";
            lblpers.Size = new Size(186, 18);
            lblpers.TabIndex = 5;
            lblpers.Text = "Salbutamol inhaler";
            //
            // lblDateCaption
            //
            lblDateCaption.Anchor = AnchorStyles.Left;
            lblDateCaption.AutoSize = true;
            lblDateCaption.BackColor = Color.Transparent;
            lblDateCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDateCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDateCaption.Location = new Point(0, 69);
            lblDateCaption.Margin = new Padding(0, 0, 12, 0);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Size = new Size(30, 16);
            lblDateCaption.TabIndex = 6;
            lblDateCaption.Text = "Date";
            //
            // lbldate
            //
            lbldate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbldate.AutoEllipsis = true;
            lbldate.BackColor = Color.Transparent;
            lbldate.Font = new Font("Segoe UI Variable Text", 9.75F);
            lbldate.ForeColor = Color.FromArgb(43, 45, 66);
            lbldate.Location = new Point(82, 68);
            lbldate.Margin = new Padding(0);
            lbldate.Name = "lbldate";
            lbldate.Size = new Size(186, 18);
            lbldate.TabIndex = 7;
            lbldate.Text = "03 Nov 2026";
            //
            // lblDoctorIdCaption
            //
            lblDoctorIdCaption.Anchor = AnchorStyles.Left;
            lblDoctorIdCaption.AutoSize = true;
            lblDoctorIdCaption.BackColor = Color.Transparent;
            lblDoctorIdCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDoctorIdCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDoctorIdCaption.Location = new Point(0, 91);
            lblDoctorIdCaption.Margin = new Padding(0, 0, 12, 0);
            lblDoctorIdCaption.Name = "lblDoctorIdCaption";
            lblDoctorIdCaption.Size = new Size(58, 16);
            lblDoctorIdCaption.TabIndex = 8;
            lblDoctorIdCaption.Text = "Doctor ID";
            //
            // lblDoctorId
            //
            lblDoctorId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblDoctorId.AutoEllipsis = true;
            lblDoctorId.BackColor = Color.Transparent;
            lblDoctorId.Font = new Font("Segoe UI Variable Text", 9.75F);
            lblDoctorId.ForeColor = Color.FromArgb(43, 45, 66);
            lblDoctorId.Location = new Point(82, 90);
            lblDoctorId.Margin = new Padding(0);
            lblDoctorId.Name = "lblDoctorId";
            lblDoctorId.Size = new Size(186, 18);
            lblDoctorId.TabIndex = 9;
            lblDoctorId.Text = "9b61d0a4-35c2-4f07-8e1b-70a5c3d9e2f6";
            //
            // pnlRecIcon
            //
            pnlRecIcon.BackColor = Color.Transparent;
            pnlRecIcon.BorderColor = Color.FromArgb(220, 238, 236);
            pnlRecIcon.CardColor = Color.FromArgb(220, 238, 236);
            pnlRecIcon.Controls.Add(picFolderIcon);
            pnlRecIcon.Location = new Point(24, 18);
            pnlRecIcon.Name = "pnlRecIcon";
            pnlRecIcon.Radius = 12;
            pnlRecIcon.Shadow = false;
            pnlRecIcon.Size = new Size(50, 50);
            pnlRecIcon.TabIndex = 0;
            //
            // picFolderIcon
            //
            picFolderIcon.BackColor = Color.Transparent;
            picFolderIcon.Image = Properties.Resources.Folder_icon;
            picFolderIcon.Location = new Point(9, 9);
            picFolderIcon.Name = "picFolderIcon";
            picFolderIcon.Size = new Size(32, 32);
            picFolderIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picFolderIcon.TabIndex = 0;
            picFolderIcon.TabStop = false;
            //
            // RecordCardView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(cardRoot);
            Font = new Font("Segoe UI Variable Text", 9F);
            Name = "RecordCardView";
            Size = new Size(478, 132);
            cardRoot.ResumeLayout(false);
            tblRecDetails.ResumeLayout(false);
            tblRecDetails.PerformLayout();
            pnlRecIcon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picFolderIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CardPanel cardRoot;
        private ModernButton btnChooseRecord;
        private TableLayoutPanel tblRecDetails;
        private Label lblRecordNo;
        private Label lblrecId;
        private Label lblDiagCaption;
        private Label lbldiagnoses;
        private Label lblPresCaption;
        private Label lblpers;
        private Label lblDateCaption;
        private Label lbldate;
        private Label lblDoctorIdCaption;
        private Label lblDoctorId;
        private CardPanel pnlRecIcon;
        private PictureBox picFolderIcon;
    }
}
