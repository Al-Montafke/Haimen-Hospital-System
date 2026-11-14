namespace Haimen_Hospital_System
{
    partial class AdminRequestInformationUpdateView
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
            lblPageSubTitle = new Label();
            pnldivider = new Panel();
            cardFind = new CardPanel();
            tblFind = new TableLayoutPanel();
            lblAdminFindCaption = new Label();
            lblAdminNationalId = new Label();
            txtNationalId = new RoundedInput();
            btnSearch = new ModernButton();
            identityBlockTarget = new IdentityBlockView();
            cardRequest = new CardPanel();
            tblRequest = new TableLayoutPanel();
            lblRequestCaption = new Label();
            pnlRequestSubject = new Panel();
            txtRequestSubject = new RoundedInput();
            lblSubjectCaption = new Label();
            pnlRequestDue = new Panel();
            hostRequestDue = new CardPanel();
            dtpRequestDue = new DateTimePicker();
            lblDueCaption = new Label();
            pnlSpacer = new Panel();
            noticeRequestInfo = new NoticeCard();
            pnlDividerBottom = new Panel();
            flowFooterButtons = new FlowLayoutPanel();
            btnSendRequest = new ModernButton();
            btnRequestCancel = new ModernButton();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            cardFind.SuspendLayout();
            tblFind.SuspendLayout();
            cardRequest.SuspendLayout();
            tblRequest.SuspendLayout();
            pnlRequestSubject.SuspendLayout();
            pnlRequestDue.SuspendLayout();
            hostRequestDue.SuspendLayout();
            flowFooterButtons.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.Transparent;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 8;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 152F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(cardFind, 0, 2);
            tblRoot.Controls.Add(identityBlockTarget, 0, 3);
            tblRoot.Controls.Add(cardRequest, 0, 4);
            tblRoot.Controls.Add(pnlSpacer, 0, 5);
            tblRoot.Controls.Add(pnlDividerBottom, 0, 6);
            tblRoot.Controls.Add(flowFooterButtons, 0, 7);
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
            flowHeader.Controls.Add(lblPageSubTitle);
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
            lblPageTitle.Text = "Request an information update";
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.TabIndex = 3;
            //
            // lblPageSubTitle
            //
            lblPageSubTitle.AutoSize = true;
            lblPageSubTitle.BackColor = Color.Transparent;
            lblPageSubTitle.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblPageSubTitle.ForeColor = Color.FromArgb(102, 106, 126);
            lblPageSubTitle.Margin = new Padding(2, 0, 0, 0);
            lblPageSubTitle.Text = "Ask a user to update the information we hold about them.";
            lblPageSubTitle.Name = "lblPageSubTitle";
            lblPageSubTitle.TabIndex = 4;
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
            // cardFind
            //
            cardFind.Dock = DockStyle.Fill;
            cardFind.BackColor = Color.Transparent;
            cardFind.Margin = new Padding(0, 8, 0, 0);
            cardFind.Padding = new Padding(22, 16, 22, 20);
            cardFind.Controls.Add(tblFind);
            cardFind.Name = "cardFind";
            cardFind.TabIndex = 6;
            //
            // tblFind
            //
            tblFind.Dock = DockStyle.Fill;
            tblFind.BackColor = Color.Transparent;
            tblFind.Margin = new Padding(0, 0, 0, 0);
            tblFind.ColumnCount = 2;
            tblFind.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblFind.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tblFind.RowCount = 3;
            tblFind.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblFind.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tblFind.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFind.Controls.Add(lblAdminFindCaption, 0, 0);
            tblFind.SetColumnSpan(lblAdminFindCaption, 2);
            tblFind.Controls.Add(lblAdminNationalId, 0, 1);
            tblFind.Controls.Add(txtNationalId, 0, 2);
            tblFind.Controls.Add(btnSearch, 1, 2);
            tblFind.Name = "tblFind";
            tblFind.TabIndex = 7;
            //
            // lblAdminFindCaption
            //
            lblAdminFindCaption.Anchor = AnchorStyles.Left;
            lblAdminFindCaption.AutoSize = true;
            lblAdminFindCaption.BackColor = Color.Transparent;
            lblAdminFindCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblAdminFindCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblAdminFindCaption.Margin = new Padding(0, 0, 0, 8);
            lblAdminFindCaption.Text = "Find user";
            lblAdminFindCaption.Name = "lblAdminFindCaption";
            lblAdminFindCaption.TabIndex = 8;
            //
            // lblAdminNationalId
            //
            lblAdminNationalId.Anchor = AnchorStyles.Left;
            lblAdminNationalId.AutoSize = true;
            lblAdminNationalId.BackColor = Color.Transparent;
            lblAdminNationalId.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblAdminNationalId.ForeColor = Color.FromArgb(102, 106, 126);
            lblAdminNationalId.Margin = new Padding(4, 0, 0, 0);
            lblAdminNationalId.Text = "NATIONAL ID";
            lblAdminNationalId.Name = "lblAdminNationalId";
            lblAdminNationalId.TabIndex = 9;
            //
            // txtNationalId
            //
            txtNationalId.Dock = DockStyle.Fill;
            txtNationalId.Margin = new Padding(0, 0, 12, 0);
            txtNationalId.MinimumSize = new Size(60, 50);
            txtNationalId.PlaceholderText = "ex: 1985-0819-4417";
            txtNationalId.Size = new Size(240, 50);
            txtNationalId.Name = "txtNationalId";
            txtNationalId.TabIndex = 10;
            //
            // btnSearch
            //
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnSearch.Margin = new Padding(0, 4, 0, 2);
            btnSearch.Size = new Size(130, 44);
            btnSearch.Text = "Search";
            btnSearch.Name = "btnSearch";
            btnSearch.TabIndex = 11;
            //
            // identityBlockTarget
            //
            identityBlockTarget.Dock = DockStyle.Fill;
            identityBlockTarget.Margin = new Padding(0, 8, 0, 0);
            identityBlockTarget.Size = new Size(980, 190);
            identityBlockTarget.Name = "identityBlockTarget";
            identityBlockTarget.UserImage = Properties.Resources.Gemini_Generated_Image_5o38gp5o38gp5o38;
            identityBlockTarget.TabIndex = 12;
            //
            // cardRequest
            //
            cardRequest.Dock = DockStyle.Fill;
            cardRequest.BackColor = Color.Transparent;
            cardRequest.Margin = new Padding(0, 0, 0, 0);
            cardRequest.Padding = new Padding(22, 16, 22, 20);
            cardRequest.Controls.Add(tblRequest);
            cardRequest.Name = "cardRequest";
            cardRequest.TabIndex = 13;
            //
            // tblRequest
            //
            tblRequest.Dock = DockStyle.Fill;
            tblRequest.BackColor = Color.Transparent;
            tblRequest.Margin = new Padding(0, 0, 0, 0);
            tblRequest.ColumnCount = 2;
            tblRequest.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRequest.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tblRequest.RowCount = 2;
            tblRequest.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblRequest.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRequest.Controls.Add(lblRequestCaption, 0, 0);
            tblRequest.SetColumnSpan(lblRequestCaption, 2);
            tblRequest.Controls.Add(pnlRequestSubject, 0, 1);
            tblRequest.Controls.Add(pnlRequestDue, 1, 1);
            tblRequest.Name = "tblRequest";
            tblRequest.TabIndex = 14;
            //
            // lblRequestCaption
            //
            lblRequestCaption.Anchor = AnchorStyles.Left;
            lblRequestCaption.AutoSize = true;
            lblRequestCaption.BackColor = Color.Transparent;
            lblRequestCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRequestCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRequestCaption.Margin = new Padding(0, 0, 0, 8);
            lblRequestCaption.Text = "Request";
            lblRequestCaption.Name = "lblRequestCaption";
            lblRequestCaption.TabIndex = 15;
            //
            // pnlRequestSubject
            //
            pnlRequestSubject.Dock = DockStyle.Fill;
            pnlRequestSubject.BackColor = Color.Transparent;
            pnlRequestSubject.Margin = new Padding(0, 0, 12, 0);
            pnlRequestSubject.Controls.Add(txtRequestSubject);
            pnlRequestSubject.Controls.Add(lblSubjectCaption);
            pnlRequestSubject.Name = "pnlRequestSubject";
            pnlRequestSubject.TabIndex = 16;
            //
            // txtRequestSubject
            //
            txtRequestSubject.Dock = DockStyle.Fill;
            txtRequestSubject.Margin = new Padding(0, 0, 0, 0);
            txtRequestSubject.MinimumSize = new Size(60, 50);
            txtRequestSubject.PlaceholderText = "ex: Updated insurance details";
            txtRequestSubject.Size = new Size(240, 50);
            txtRequestSubject.Name = "txtRequestSubject";
            txtRequestSubject.TabIndex = 17;
            //
            // lblSubjectCaption
            //
            lblSubjectCaption.Dock = DockStyle.Top;
            lblSubjectCaption.BackColor = Color.Transparent;
            lblSubjectCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblSubjectCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSubjectCaption.Size = new Size(100, 22);
            lblSubjectCaption.TextAlign = ContentAlignment.BottomLeft;
            lblSubjectCaption.Text = "SUBJECT";
            lblSubjectCaption.Name = "lblSubjectCaption";
            lblSubjectCaption.TabIndex = 18;
            //
            // pnlRequestDue
            //
            pnlRequestDue.Dock = DockStyle.Fill;
            pnlRequestDue.BackColor = Color.Transparent;
            pnlRequestDue.Margin = new Padding(0, 0, 0, 0);
            pnlRequestDue.Controls.Add(hostRequestDue);
            pnlRequestDue.Controls.Add(lblDueCaption);
            pnlRequestDue.Name = "pnlRequestDue";
            pnlRequestDue.TabIndex = 19;
            //
            // hostRequestDue
            //
            hostRequestDue.Dock = DockStyle.Fill;
            hostRequestDue.BackColor = Color.Transparent;
            hostRequestDue.BorderColor = Color.FromArgb(236, 229, 220);
            hostRequestDue.CardColor = Color.FromArgb(250, 247, 242);
            hostRequestDue.Margin = new Padding(4, 4, 4, 4);
            hostRequestDue.Padding = new Padding(14, 11, 12, 0);
            hostRequestDue.Radius = 11;
            hostRequestDue.Shadow = false;
            hostRequestDue.Size = new Size(240, 50);
            hostRequestDue.MinimumSize = new Size(60, 50);
            hostRequestDue.Controls.Add(dtpRequestDue);
            hostRequestDue.Name = "hostRequestDue";
            hostRequestDue.TabIndex = 20;
            //
            // dtpRequestDue
            //
            dtpRequestDue.Dock = DockStyle.Top;
            dtpRequestDue.Font = new Font("Segoe UI Variable Text", 10.5F);
            dtpRequestDue.Format = DateTimePickerFormat.Short;
            dtpRequestDue.Name = "dtpRequestDue";
            dtpRequestDue.TabIndex = 21;
            //
            // lblDueCaption
            //
            lblDueCaption.Dock = DockStyle.Top;
            lblDueCaption.BackColor = Color.Transparent;
            lblDueCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDueCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDueCaption.Size = new Size(100, 22);
            lblDueCaption.TextAlign = ContentAlignment.BottomLeft;
            lblDueCaption.Text = "REQUEST DUE";
            lblDueCaption.Name = "lblDueCaption";
            lblDueCaption.TabIndex = 22;
            //
            // noticeRequestInfo
            //
            noticeRequestInfo.Dock = DockStyle.Top;
            noticeRequestInfo.IconGlyph = "";
            noticeRequestInfo.Message = "The request is emailed to the user and stays on their home page until they answer it.";
            noticeRequestInfo.Margin = new Padding(0, 0, 0, 0);
            noticeRequestInfo.Size = new Size(980, 86);
            noticeRequestInfo.Name = "noticeRequestInfo";
            noticeRequestInfo.TabIndex = 70;
            //
            // pnlSpacer
            //
            pnlSpacer.Dock = DockStyle.Fill;
            pnlSpacer.BackColor = Color.Transparent;
            pnlSpacer.Margin = new Padding(0, 0, 0, 0);
            pnlSpacer.Controls.Add(noticeRequestInfo);
            pnlSpacer.Name = "pnlSpacer";
            pnlSpacer.TabIndex = 23;
            //
            // pnlDividerBottom
            //
            pnlDividerBottom.Dock = DockStyle.Fill;
            pnlDividerBottom.BackColor = Color.FromArgb(236, 229, 220);
            pnlDividerBottom.Margin = new Padding(0, 0, 0, 0);
            pnlDividerBottom.Size = new Size(100, 1);
            pnlDividerBottom.Name = "pnlDividerBottom";
            pnlDividerBottom.TabIndex = 24;
            //
            // flowFooterButtons
            //
            flowFooterButtons.Dock = DockStyle.Fill;
            flowFooterButtons.BackColor = Color.Transparent;
            flowFooterButtons.FlowDirection = FlowDirection.RightToLeft;
            flowFooterButtons.Margin = new Padding(0, 0, 0, 0);
            flowFooterButtons.WrapContents = false;
            flowFooterButtons.Controls.Add(btnSendRequest);
            flowFooterButtons.Controls.Add(btnRequestCancel);
            flowFooterButtons.Name = "flowFooterButtons";
            flowFooterButtons.TabIndex = 25;
            //
            // btnSendRequest
            //
            btnSendRequest.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnSendRequest.Margin = new Padding(8, 10, 6, 0);
            btnSendRequest.Size = new Size(160, 44);
            btnSendRequest.Text = "Send request";
            btnSendRequest.Name = "btnSendRequest";
            btnSendRequest.TabIndex = 26;
            //
            // btnRequestCancel
            //
            btnRequestCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRequestCancel.Margin = new Padding(8, 10, 6, 0);
            btnRequestCancel.Size = new Size(110, 44);
            btnRequestCancel.Text = "Cancel";
            btnRequestCancel.Variant = ButtonVariant.Ghost;
            btnRequestCancel.Name = "btnRequestCancel";
            btnRequestCancel.TabIndex = 27;
            //
            // AdminRequestInformationUpdateView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "AdminRequestInformationUpdateView";
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            cardFind.ResumeLayout(false);
            tblFind.ResumeLayout(false);
            cardRequest.ResumeLayout(false);
            tblRequest.ResumeLayout(false);
            pnlRequestSubject.ResumeLayout(false);
            pnlRequestDue.ResumeLayout(false);
            hostRequestDue.ResumeLayout(false);
            flowFooterButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            cardFind.PerformLayout();
            tblFind.PerformLayout();
            cardRequest.PerformLayout();
            tblRequest.PerformLayout();
            pnlRequestSubject.PerformLayout();
            pnlRequestDue.PerformLayout();
            hostRequestDue.PerformLayout();
            flowFooterButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtNationalId, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtNationalId, -32);
            errorProvider.SetIconAlignment(txtRequestSubject, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtRequestSubject, -32);
            errorProvider.SetIconAlignment(dtpRequestDue, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(dtpRequestDue, -50);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblHeader;
        private FlowLayoutPanel flowHeader;
        private Label lblPageTitle;
        private Label lblPageSubTitle;
        private Panel pnldivider;
        private CardPanel cardFind;
        private TableLayoutPanel tblFind;
        private Label lblAdminFindCaption;
        private Label lblAdminNationalId;
        private RoundedInput txtNationalId;
        private ModernButton btnSearch;
        private IdentityBlockView identityBlockTarget;
        private CardPanel cardRequest;
        private TableLayoutPanel tblRequest;
        private Label lblRequestCaption;
        private Panel pnlRequestSubject;
        private RoundedInput txtRequestSubject;
        private Label lblSubjectCaption;
        private Panel pnlRequestDue;
        private CardPanel hostRequestDue;
        private DateTimePicker dtpRequestDue;
        private Label lblDueCaption;
        private Panel pnlSpacer;
        private Panel pnlDividerBottom;
        private FlowLayoutPanel flowFooterButtons;
        private ModernButton btnSendRequest;
        private ModernButton btnRequestCancel;
        private NoticeCard noticeRequestInfo;
        private ErrorProvider errorProvider;
    }
}
