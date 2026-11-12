namespace Haimen_Hospital_System
{
    partial class IdentityBlockView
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
            tblIdentity = new TableLayoutPanel();
            pnlIdentityEthnicityRow = new Panel();
            lblIdentityEthnicity = new Label();
            lblIdentityEthnicityCaption = new Label();
            pnlIdentityEmailRow = new Panel();
            lblIdentityEmail = new Label();
            lblIdentityEmailCaption = new Label();
            pnlIdentityBirthdayRow = new Panel();
            lblIdentityBirthday = new Label();
            lblIdentityBirthdayCaption = new Label();
            pnlIdentityAgeRow = new Panel();
            lblIdentityAge = new Label();
            lblIdentityAgeCaption = new Label();
            pnlIdentityGenderRow = new Panel();
            lblIdentityGender = new Label();
            lblIdentityGenderCaption = new Label();
            pnlIdentityNameRow = new Panel();
            lblIdentityName = new Label();
            lblIdentityNameCaption = new Label();
            pnlIdentityNationalIdRow = new Panel();
            lblIdentityNationalId = new Label();
            lblIdentityNationalIdCaption = new Label();
            pnlIdentityUserIdRow = new Panel();
            lblIdentityUserId = new Label();
            lblIdentityUserIdCaption = new Label();
            pnlIdentityPhoto = new Panel();
            picIdentityPhoto = new RoundPicture();
            cardRoot.SuspendLayout();
            tblIdentity.SuspendLayout();
            pnlIdentityUserIdRow.SuspendLayout();
            pnlIdentityNationalIdRow.SuspendLayout();
            pnlIdentityNameRow.SuspendLayout();
            pnlIdentityGenderRow.SuspendLayout();
            pnlIdentityAgeRow.SuspendLayout();
            pnlIdentityBirthdayRow.SuspendLayout();
            pnlIdentityEmailRow.SuspendLayout();
            pnlIdentityEthnicityRow.SuspendLayout();
            pnlIdentityPhoto.SuspendLayout();
            SuspendLayout();
            //
            // cardRoot
            //
            cardRoot.BackColor = Color.White;
            cardRoot.Controls.Add(tblIdentity);
            cardRoot.Controls.Add(pnlIdentityPhoto);
            cardRoot.Dock = DockStyle.Fill;
            cardRoot.Location = new Point(0, 0);
            cardRoot.Name = "cardRoot";
            cardRoot.Size = new Size(980, 190);
            cardRoot.TabIndex = 0;
            //
            // tblIdentity
            //
            tblIdentity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tblIdentity.BackColor = Color.Transparent;
            tblIdentity.ColumnCount = 4;
            tblIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tblIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblIdentity.Controls.Add(pnlIdentityUserIdRow, 0, 0);
            tblIdentity.Controls.Add(pnlIdentityNationalIdRow, 1, 0);
            tblIdentity.Controls.Add(pnlIdentityNameRow, 2, 0);
            tblIdentity.Controls.Add(pnlIdentityGenderRow, 3, 0);
            tblIdentity.Controls.Add(pnlIdentityAgeRow, 0, 1);
            tblIdentity.Controls.Add(pnlIdentityBirthdayRow, 1, 1);
            tblIdentity.Controls.Add(pnlIdentityEmailRow, 2, 1);
            tblIdentity.Controls.Add(pnlIdentityEthnicityRow, 3, 1);
            tblIdentity.Location = new Point(170, 30);
            tblIdentity.Margin = new Padding(0);
            tblIdentity.Name = "tblIdentity";
            tblIdentity.RowCount = 2;
            tblIdentity.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblIdentity.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblIdentity.Size = new Size(782, 126);
            tblIdentity.TabIndex = 1;
            //
            // pnlIdentityUserIdRow
            //
            pnlIdentityUserIdRow.BackColor = Color.Transparent;
            pnlIdentityUserIdRow.Controls.Add(lblIdentityUserId);
            pnlIdentityUserIdRow.Controls.Add(lblIdentityUserIdCaption);
            pnlIdentityUserIdRow.Dock = DockStyle.Fill;
            pnlIdentityUserIdRow.Margin = new Padding(0);
            pnlIdentityUserIdRow.Name = "pnlIdentityUserIdRow";
            pnlIdentityUserIdRow.Size = new Size(170, 63);
            pnlIdentityUserIdRow.TabIndex = 0;
            //
            // lblIdentityUserId
            //
            lblIdentityUserId.AutoEllipsis = true;
            lblIdentityUserId.BackColor = Color.Transparent;
            lblIdentityUserId.Dock = DockStyle.Fill;
            lblIdentityUserId.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityUserId.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityUserId.Location = new Point(0, 18);
            lblIdentityUserId.Name = "lblIdentityUserId";
            lblIdentityUserId.Size = new Size(170, 45);
            lblIdentityUserId.TabIndex = 1;
            lblIdentityUserId.Text = "HMN-20418";
            //
            // lblIdentityUserIdCaption
            //
            lblIdentityUserIdCaption.BackColor = Color.Transparent;
            lblIdentityUserIdCaption.Dock = DockStyle.Top;
            lblIdentityUserIdCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityUserIdCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityUserIdCaption.Location = new Point(0, 0);
            lblIdentityUserIdCaption.Name = "lblIdentityUserIdCaption";
            lblIdentityUserIdCaption.Size = new Size(170, 18);
            lblIdentityUserIdCaption.TabIndex = 0;
            lblIdentityUserIdCaption.Text = "USER ID";
            //
            // pnlIdentityNationalIdRow
            //
            pnlIdentityNationalIdRow.BackColor = Color.Transparent;
            pnlIdentityNationalIdRow.Controls.Add(lblIdentityNationalId);
            pnlIdentityNationalIdRow.Controls.Add(lblIdentityNationalIdCaption);
            pnlIdentityNationalIdRow.Dock = DockStyle.Fill;
            pnlIdentityNationalIdRow.Margin = new Padding(0);
            pnlIdentityNationalIdRow.Name = "pnlIdentityNationalIdRow";
            pnlIdentityNationalIdRow.Size = new Size(170, 63);
            pnlIdentityNationalIdRow.TabIndex = 1;
            //
            // lblIdentityNationalId
            //
            lblIdentityNationalId.AutoEllipsis = true;
            lblIdentityNationalId.BackColor = Color.Transparent;
            lblIdentityNationalId.Dock = DockStyle.Fill;
            lblIdentityNationalId.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityNationalId.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityNationalId.Location = new Point(0, 18);
            lblIdentityNationalId.Name = "lblIdentityNationalId";
            lblIdentityNationalId.Size = new Size(170, 45);
            lblIdentityNationalId.TabIndex = 1;
            lblIdentityNationalId.Text = "1999-0412-7731";
            //
            // lblIdentityNationalIdCaption
            //
            lblIdentityNationalIdCaption.BackColor = Color.Transparent;
            lblIdentityNationalIdCaption.Dock = DockStyle.Top;
            lblIdentityNationalIdCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityNationalIdCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityNationalIdCaption.Location = new Point(0, 0);
            lblIdentityNationalIdCaption.Name = "lblIdentityNationalIdCaption";
            lblIdentityNationalIdCaption.Size = new Size(170, 18);
            lblIdentityNationalIdCaption.TabIndex = 0;
            lblIdentityNationalIdCaption.Text = "NATIONAL ID";
            //
            // pnlIdentityNameRow
            //
            pnlIdentityNameRow.BackColor = Color.Transparent;
            pnlIdentityNameRow.Controls.Add(lblIdentityName);
            pnlIdentityNameRow.Controls.Add(lblIdentityNameCaption);
            pnlIdentityNameRow.Dock = DockStyle.Fill;
            pnlIdentityNameRow.Margin = new Padding(0);
            pnlIdentityNameRow.Name = "pnlIdentityNameRow";
            pnlIdentityNameRow.Size = new Size(170, 63);
            pnlIdentityNameRow.TabIndex = 2;
            //
            // lblIdentityName
            //
            lblIdentityName.AutoEllipsis = true;
            lblIdentityName.BackColor = Color.Transparent;
            lblIdentityName.Dock = DockStyle.Fill;
            lblIdentityName.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityName.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityName.Location = new Point(0, 18);
            lblIdentityName.Name = "lblIdentityName";
            lblIdentityName.Size = new Size(170, 45);
            lblIdentityName.TabIndex = 1;
            lblIdentityName.Text = "Priya Nair";
            //
            // lblIdentityNameCaption
            //
            lblIdentityNameCaption.BackColor = Color.Transparent;
            lblIdentityNameCaption.Dock = DockStyle.Top;
            lblIdentityNameCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityNameCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityNameCaption.Location = new Point(0, 0);
            lblIdentityNameCaption.Name = "lblIdentityNameCaption";
            lblIdentityNameCaption.Size = new Size(170, 18);
            lblIdentityNameCaption.TabIndex = 0;
            lblIdentityNameCaption.Text = "NAME";
            //
            // pnlIdentityGenderRow
            //
            pnlIdentityGenderRow.BackColor = Color.Transparent;
            pnlIdentityGenderRow.Controls.Add(lblIdentityGender);
            pnlIdentityGenderRow.Controls.Add(lblIdentityGenderCaption);
            pnlIdentityGenderRow.Dock = DockStyle.Fill;
            pnlIdentityGenderRow.Margin = new Padding(0);
            pnlIdentityGenderRow.Name = "pnlIdentityGenderRow";
            pnlIdentityGenderRow.Size = new Size(170, 63);
            pnlIdentityGenderRow.TabIndex = 3;
            //
            // lblIdentityGender
            //
            lblIdentityGender.AutoEllipsis = true;
            lblIdentityGender.BackColor = Color.Transparent;
            lblIdentityGender.Dock = DockStyle.Fill;
            lblIdentityGender.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityGender.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityGender.Location = new Point(0, 18);
            lblIdentityGender.Name = "lblIdentityGender";
            lblIdentityGender.Size = new Size(170, 45);
            lblIdentityGender.TabIndex = 1;
            lblIdentityGender.Text = "Female";
            //
            // lblIdentityGenderCaption
            //
            lblIdentityGenderCaption.BackColor = Color.Transparent;
            lblIdentityGenderCaption.Dock = DockStyle.Top;
            lblIdentityGenderCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityGenderCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityGenderCaption.Location = new Point(0, 0);
            lblIdentityGenderCaption.Name = "lblIdentityGenderCaption";
            lblIdentityGenderCaption.Size = new Size(170, 18);
            lblIdentityGenderCaption.TabIndex = 0;
            lblIdentityGenderCaption.Text = "GENDER";
            //
            // pnlIdentityAgeRow
            //
            pnlIdentityAgeRow.BackColor = Color.Transparent;
            pnlIdentityAgeRow.Controls.Add(lblIdentityAge);
            pnlIdentityAgeRow.Controls.Add(lblIdentityAgeCaption);
            pnlIdentityAgeRow.Dock = DockStyle.Fill;
            pnlIdentityAgeRow.Margin = new Padding(0);
            pnlIdentityAgeRow.Name = "pnlIdentityAgeRow";
            pnlIdentityAgeRow.Size = new Size(170, 63);
            pnlIdentityAgeRow.TabIndex = 4;
            //
            // lblIdentityAge
            //
            lblIdentityAge.AutoEllipsis = true;
            lblIdentityAge.BackColor = Color.Transparent;
            lblIdentityAge.Dock = DockStyle.Fill;
            lblIdentityAge.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityAge.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityAge.Location = new Point(0, 18);
            lblIdentityAge.Name = "lblIdentityAge";
            lblIdentityAge.Size = new Size(170, 45);
            lblIdentityAge.TabIndex = 1;
            lblIdentityAge.Text = "27";
            //
            // lblIdentityAgeCaption
            //
            lblIdentityAgeCaption.BackColor = Color.Transparent;
            lblIdentityAgeCaption.Dock = DockStyle.Top;
            lblIdentityAgeCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityAgeCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityAgeCaption.Location = new Point(0, 0);
            lblIdentityAgeCaption.Name = "lblIdentityAgeCaption";
            lblIdentityAgeCaption.Size = new Size(170, 18);
            lblIdentityAgeCaption.TabIndex = 0;
            lblIdentityAgeCaption.Text = "AGE";
            //
            // pnlIdentityBirthdayRow
            //
            pnlIdentityBirthdayRow.BackColor = Color.Transparent;
            pnlIdentityBirthdayRow.Controls.Add(lblIdentityBirthday);
            pnlIdentityBirthdayRow.Controls.Add(lblIdentityBirthdayCaption);
            pnlIdentityBirthdayRow.Dock = DockStyle.Fill;
            pnlIdentityBirthdayRow.Margin = new Padding(0);
            pnlIdentityBirthdayRow.Name = "pnlIdentityBirthdayRow";
            pnlIdentityBirthdayRow.Size = new Size(170, 63);
            pnlIdentityBirthdayRow.TabIndex = 5;
            //
            // lblIdentityBirthday
            //
            lblIdentityBirthday.AutoEllipsis = true;
            lblIdentityBirthday.BackColor = Color.Transparent;
            lblIdentityBirthday.Dock = DockStyle.Fill;
            lblIdentityBirthday.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityBirthday.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityBirthday.Location = new Point(0, 18);
            lblIdentityBirthday.Name = "lblIdentityBirthday";
            lblIdentityBirthday.Size = new Size(170, 45);
            lblIdentityBirthday.TabIndex = 1;
            lblIdentityBirthday.Text = "12 Apr 1999";
            //
            // lblIdentityBirthdayCaption
            //
            lblIdentityBirthdayCaption.BackColor = Color.Transparent;
            lblIdentityBirthdayCaption.Dock = DockStyle.Top;
            lblIdentityBirthdayCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityBirthdayCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityBirthdayCaption.Location = new Point(0, 0);
            lblIdentityBirthdayCaption.Name = "lblIdentityBirthdayCaption";
            lblIdentityBirthdayCaption.Size = new Size(170, 18);
            lblIdentityBirthdayCaption.TabIndex = 0;
            lblIdentityBirthdayCaption.Text = "BIRTHDAY";
            //
            // pnlIdentityEmailRow
            //
            pnlIdentityEmailRow.BackColor = Color.Transparent;
            pnlIdentityEmailRow.Controls.Add(lblIdentityEmail);
            pnlIdentityEmailRow.Controls.Add(lblIdentityEmailCaption);
            pnlIdentityEmailRow.Dock = DockStyle.Fill;
            pnlIdentityEmailRow.Margin = new Padding(0);
            pnlIdentityEmailRow.Name = "pnlIdentityEmailRow";
            pnlIdentityEmailRow.Size = new Size(170, 63);
            pnlIdentityEmailRow.TabIndex = 6;
            //
            // lblIdentityEmail
            //
            lblIdentityEmail.AutoEllipsis = true;
            lblIdentityEmail.BackColor = Color.Transparent;
            lblIdentityEmail.Dock = DockStyle.Fill;
            lblIdentityEmail.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityEmail.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityEmail.Location = new Point(0, 18);
            lblIdentityEmail.Name = "lblIdentityEmail";
            lblIdentityEmail.Size = new Size(170, 45);
            lblIdentityEmail.TabIndex = 1;
            lblIdentityEmail.Text = "priya.nair@example.com";
            //
            // lblIdentityEmailCaption
            //
            lblIdentityEmailCaption.BackColor = Color.Transparent;
            lblIdentityEmailCaption.Dock = DockStyle.Top;
            lblIdentityEmailCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityEmailCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityEmailCaption.Location = new Point(0, 0);
            lblIdentityEmailCaption.Name = "lblIdentityEmailCaption";
            lblIdentityEmailCaption.Size = new Size(170, 18);
            lblIdentityEmailCaption.TabIndex = 0;
            lblIdentityEmailCaption.Text = "EMAIL";
            //
            // pnlIdentityEthnicityRow
            //
            pnlIdentityEthnicityRow.BackColor = Color.Transparent;
            pnlIdentityEthnicityRow.Controls.Add(lblIdentityEthnicity);
            pnlIdentityEthnicityRow.Controls.Add(lblIdentityEthnicityCaption);
            pnlIdentityEthnicityRow.Dock = DockStyle.Fill;
            pnlIdentityEthnicityRow.Margin = new Padding(0);
            pnlIdentityEthnicityRow.Name = "pnlIdentityEthnicityRow";
            pnlIdentityEthnicityRow.Size = new Size(170, 63);
            pnlIdentityEthnicityRow.TabIndex = 7;
            //
            // lblIdentityEthnicity
            //
            lblIdentityEthnicity.AutoEllipsis = true;
            lblIdentityEthnicity.BackColor = Color.Transparent;
            lblIdentityEthnicity.Dock = DockStyle.Fill;
            lblIdentityEthnicity.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblIdentityEthnicity.ForeColor = Color.FromArgb(43, 45, 66);
            lblIdentityEthnicity.Location = new Point(0, 18);
            lblIdentityEthnicity.Name = "lblIdentityEthnicity";
            lblIdentityEthnicity.Size = new Size(170, 45);
            lblIdentityEthnicity.TabIndex = 1;
            lblIdentityEthnicity.Text = "Not stated";
            //
            // lblIdentityEthnicityCaption
            //
            lblIdentityEthnicityCaption.BackColor = Color.Transparent;
            lblIdentityEthnicityCaption.Dock = DockStyle.Top;
            lblIdentityEthnicityCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblIdentityEthnicityCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblIdentityEthnicityCaption.Location = new Point(0, 0);
            lblIdentityEthnicityCaption.Name = "lblIdentityEthnicityCaption";
            lblIdentityEthnicityCaption.Size = new Size(170, 18);
            lblIdentityEthnicityCaption.TabIndex = 0;
            lblIdentityEthnicityCaption.Text = "ETHNICITY";
            //
            // pnlIdentityPhoto
            //
            pnlIdentityPhoto.BackColor = Color.Transparent;
            pnlIdentityPhoto.Controls.Add(picIdentityPhoto);
            pnlIdentityPhoto.Location = new Point(28, 32);
            pnlIdentityPhoto.Name = "pnlIdentityPhoto";
            pnlIdentityPhoto.Size = new Size(120, 120);
            pnlIdentityPhoto.TabIndex = 0;
            //
            // picIdentityPhoto
            //
            picIdentityPhoto.BackColor = Color.Transparent;
            picIdentityPhoto.Dock = DockStyle.Fill;
            picIdentityPhoto.Initials = "PN";
            picIdentityPhoto.Location = new Point(0, 0);
            picIdentityPhoto.Name = "picIdentityPhoto";
            picIdentityPhoto.Size = new Size(120, 120);
            picIdentityPhoto.TabIndex = 0;
            picIdentityPhoto.TabStop = false;
            //
            // IdentityBlockView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(cardRoot);
            Font = new Font("Segoe UI Variable Text", 9F);
            Name = "IdentityBlockView";
            Size = new Size(980, 190);
            cardRoot.ResumeLayout(false);
            tblIdentity.ResumeLayout(false);
            pnlIdentityUserIdRow.ResumeLayout(false);
            pnlIdentityNationalIdRow.ResumeLayout(false);
            pnlIdentityNameRow.ResumeLayout(false);
            pnlIdentityGenderRow.ResumeLayout(false);
            pnlIdentityAgeRow.ResumeLayout(false);
            pnlIdentityBirthdayRow.ResumeLayout(false);
            pnlIdentityEmailRow.ResumeLayout(false);
            pnlIdentityEthnicityRow.ResumeLayout(false);
            pnlIdentityPhoto.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CardPanel cardRoot;
        private TableLayoutPanel tblIdentity;
        private Panel pnlIdentityEthnicityRow;
        private Label lblIdentityEthnicity;
        private Label lblIdentityEthnicityCaption;
        private Panel pnlIdentityEmailRow;
        private Label lblIdentityEmail;
        private Label lblIdentityEmailCaption;
        private Panel pnlIdentityBirthdayRow;
        private Label lblIdentityBirthday;
        private Label lblIdentityBirthdayCaption;
        private Panel pnlIdentityAgeRow;
        private Label lblIdentityAge;
        private Label lblIdentityAgeCaption;
        private Panel pnlIdentityGenderRow;
        private Label lblIdentityGender;
        private Label lblIdentityGenderCaption;
        private Panel pnlIdentityNameRow;
        private Label lblIdentityName;
        private Label lblIdentityNameCaption;
        private Panel pnlIdentityNationalIdRow;
        private Label lblIdentityNationalId;
        private Label lblIdentityNationalIdCaption;
        private Panel pnlIdentityUserIdRow;
        private Label lblIdentityUserId;
        private Label lblIdentityUserIdCaption;
        private Panel pnlIdentityPhoto;
        private RoundPicture picIdentityPhoto;
    }
}
