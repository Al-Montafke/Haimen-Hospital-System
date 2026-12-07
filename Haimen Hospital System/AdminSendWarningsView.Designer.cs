namespace Haimen_Hospital_System
{
    partial class AdminSendWarningsView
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
            cardWarning = new CardPanel();
            tblWarning = new TableLayoutPanel();
            lblWarningCaption = new Label();
            pnlWarningReason = new Panel();
            hostWarningReason = new CardPanel();
            cmbWarningReason = new ComboBox();
            lblWarningReasonCaption = new Label();
            pnlWarningMessage = new Panel();
            hostWarningMessage = new CardPanel();
            txtWarningMessage = new TextBox();
            lblWarningMessageCaption = new Label();
            pnlWarningBotDivider = new Panel();
            flowFooterButtons = new FlowLayoutPanel();
            btnSendWarning = new ModernButton();
            btnWarningCancel = new ModernButton();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            cardFind.SuspendLayout();
            tblFind.SuspendLayout();
            cardWarning.SuspendLayout();
            tblWarning.SuspendLayout();
            pnlWarningReason.SuspendLayout();
            hostWarningReason.SuspendLayout();
            pnlWarningMessage.SuspendLayout();
            hostWarningMessage.SuspendLayout();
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
            tblRoot.RowCount = 7;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(cardFind, 0, 2);
            tblRoot.Controls.Add(identityBlockTarget, 0, 3);
            tblRoot.Controls.Add(cardWarning, 0, 4);
            tblRoot.Controls.Add(pnlWarningBotDivider, 0, 5);
            tblRoot.Controls.Add(flowFooterButtons, 0, 6);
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
            lblPageTitle.Text = "Send a warning";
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
            lblPageSubTitle.Text = "Let a user know about a problem with their record.";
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
            // cardWarning
            //
            cardWarning.Dock = DockStyle.Fill;
            cardWarning.BackColor = Color.Transparent;
            cardWarning.Margin = new Padding(0, 0, 0, 0);
            cardWarning.Padding = new Padding(22, 16, 22, 20);
            cardWarning.Controls.Add(tblWarning);
            cardWarning.Name = "cardWarning";
            cardWarning.TabIndex = 13;
            //
            // tblWarning
            //
            tblWarning.Dock = DockStyle.Fill;
            tblWarning.BackColor = Color.Transparent;
            tblWarning.Margin = new Padding(0, 0, 0, 0);
            tblWarning.ColumnCount = 2;
            tblWarning.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            tblWarning.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblWarning.RowCount = 3;
            tblWarning.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblWarning.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblWarning.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblWarning.Controls.Add(lblWarningCaption, 0, 0);
            tblWarning.SetColumnSpan(lblWarningCaption, 2);
            tblWarning.Controls.Add(pnlWarningReason, 0, 1);
            tblWarning.Controls.Add(pnlWarningMessage, 0, 2);
            tblWarning.SetColumnSpan(pnlWarningMessage, 2);
            tblWarning.Name = "tblWarning";
            tblWarning.TabIndex = 14;
            //
            // lblWarningCaption
            //
            lblWarningCaption.Anchor = AnchorStyles.Left;
            lblWarningCaption.AutoSize = true;
            lblWarningCaption.BackColor = Color.Transparent;
            lblWarningCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblWarningCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblWarningCaption.Margin = new Padding(0, 0, 0, 8);
            lblWarningCaption.Text = "Warning";
            lblWarningCaption.Name = "lblWarningCaption";
            lblWarningCaption.TabIndex = 15;
            //
            // pnlWarningReason
            //
            pnlWarningReason.Dock = DockStyle.Fill;
            pnlWarningReason.BackColor = Color.Transparent;
            pnlWarningReason.Margin = new Padding(0, 0, 0, 8);
            pnlWarningReason.Controls.Add(hostWarningReason);
            pnlWarningReason.Controls.Add(lblWarningReasonCaption);
            pnlWarningReason.Name = "pnlWarningReason";
            pnlWarningReason.TabIndex = 16;
            //
            // hostWarningReason
            //
            hostWarningReason.Dock = DockStyle.Fill;
            hostWarningReason.BackColor = Color.Transparent;
            hostWarningReason.BorderColor = Color.FromArgb(236, 229, 220);
            hostWarningReason.CardColor = Color.FromArgb(250, 247, 242);
            hostWarningReason.Margin = new Padding(4, 4, 4, 4);
            hostWarningReason.Padding = new Padding(14, 9, 12, 0);
            hostWarningReason.Radius = 11;
            hostWarningReason.Shadow = false;
            hostWarningReason.Size = new Size(240, 46);
            hostWarningReason.MinimumSize = new Size(60, 46);
            hostWarningReason.Controls.Add(cmbWarningReason);
            hostWarningReason.Name = "hostWarningReason";
            hostWarningReason.TabIndex = 17;
            //
            // cmbWarningReason
            //
            cmbWarningReason.Dock = DockStyle.Top;
            cmbWarningReason.BackColor = Color.FromArgb(250, 247, 242);
            cmbWarningReason.DropDownStyle = ComboBoxStyle.DropDown;
            cmbWarningReason.FlatStyle = FlatStyle.Flat;
            cmbWarningReason.Font = new Font("Segoe UI Variable Text", 10.5F);
            cmbWarningReason.ForeColor = Color.FromArgb(43, 45, 66);
            cmbWarningReason.FormattingEnabled = true;
            cmbWarningReason.Items.AddRange(new object[] { "Out-Of-Date Document", "Wrong data provided", "Missing information required" });
            cmbWarningReason.Text = "Choose a reason";
            cmbWarningReason.Name = "cmbWarningReason";
            cmbWarningReason.TabIndex = 18;
            //
            // lblWarningReasonCaption
            //
            lblWarningReasonCaption.Dock = DockStyle.Top;
            lblWarningReasonCaption.BackColor = Color.Transparent;
            lblWarningReasonCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblWarningReasonCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblWarningReasonCaption.Size = new Size(100, 22);
            lblWarningReasonCaption.TextAlign = ContentAlignment.BottomLeft;
            lblWarningReasonCaption.Text = "REASON";
            lblWarningReasonCaption.Name = "lblWarningReasonCaption";
            lblWarningReasonCaption.TabIndex = 19;
            //
            // pnlWarningMessage
            //
            pnlWarningMessage.Dock = DockStyle.Fill;
            pnlWarningMessage.BackColor = Color.Transparent;
            pnlWarningMessage.Margin = new Padding(0, 0, 0, 0);
            pnlWarningMessage.Controls.Add(hostWarningMessage);
            pnlWarningMessage.Controls.Add(lblWarningMessageCaption);
            pnlWarningMessage.Name = "pnlWarningMessage";
            pnlWarningMessage.TabIndex = 20;
            //
            // hostWarningMessage
            //
            hostWarningMessage.Dock = DockStyle.Fill;
            hostWarningMessage.BackColor = Color.Transparent;
            hostWarningMessage.BorderColor = Color.FromArgb(236, 229, 220);
            hostWarningMessage.CardColor = Color.FromArgb(250, 247, 242);
            hostWarningMessage.Margin = new Padding(4, 4, 4, 4);
            hostWarningMessage.Padding = new Padding(14, 10, 10, 10);
            hostWarningMessage.Radius = 11;
            hostWarningMessage.Shadow = false;
            hostWarningMessage.Controls.Add(txtWarningMessage);
            hostWarningMessage.Name = "hostWarningMessage";
            hostWarningMessage.TabIndex = 21;
            //
            // txtWarningMessage
            //
            txtWarningMessage.BackColor = Color.FromArgb(250, 247, 242);
            txtWarningMessage.BorderStyle = BorderStyle.None;
            txtWarningMessage.Dock = DockStyle.Fill;
            txtWarningMessage.Font = new Font("Segoe UI Variable Text", 10.5F);
            txtWarningMessage.ForeColor = Color.FromArgb(43, 45, 66);
            txtWarningMessage.Multiline = true;
            txtWarningMessage.PlaceholderText = "Write the message the user will see.";
            txtWarningMessage.Name = "txtWarningMessage";
            txtWarningMessage.TabIndex = 22;
            //
            // lblWarningMessageCaption
            //
            lblWarningMessageCaption.Dock = DockStyle.Top;
            lblWarningMessageCaption.BackColor = Color.Transparent;
            lblWarningMessageCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblWarningMessageCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblWarningMessageCaption.Size = new Size(100, 22);
            lblWarningMessageCaption.TextAlign = ContentAlignment.BottomLeft;
            lblWarningMessageCaption.Text = "MESSAGE";
            lblWarningMessageCaption.Name = "lblWarningMessageCaption";
            lblWarningMessageCaption.TabIndex = 23;
            //
            // pnlWarningBotDivider
            //
            pnlWarningBotDivider.Dock = DockStyle.Fill;
            pnlWarningBotDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlWarningBotDivider.Margin = new Padding(0, 0, 0, 0);
            pnlWarningBotDivider.Size = new Size(100, 1);
            pnlWarningBotDivider.Name = "pnlWarningBotDivider";
            pnlWarningBotDivider.TabIndex = 24;
            //
            // flowFooterButtons
            //
            flowFooterButtons.Dock = DockStyle.Fill;
            flowFooterButtons.BackColor = Color.Transparent;
            flowFooterButtons.FlowDirection = FlowDirection.RightToLeft;
            flowFooterButtons.Margin = new Padding(0, 0, 0, 0);
            flowFooterButtons.WrapContents = false;
            flowFooterButtons.Controls.Add(btnSendWarning);
            flowFooterButtons.Controls.Add(btnWarningCancel);
            flowFooterButtons.Name = "flowFooterButtons";
            flowFooterButtons.TabIndex = 25;
            //
            // btnSendWarning
            //
            btnSendWarning.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnSendWarning.Margin = new Padding(8, 10, 6, 0);
            btnSendWarning.Size = new Size(160, 44);
            btnSendWarning.Text = "Send warning";
            btnSendWarning.Variant = ButtonVariant.Danger;
            btnSendWarning.Name = "btnSendWarning";
            btnSendWarning.TabIndex = 26;
            //
            // btnWarningCancel
            //
            btnWarningCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnWarningCancel.Margin = new Padding(8, 10, 6, 0);
            btnWarningCancel.Size = new Size(110, 44);
            btnWarningCancel.Text = "Cancel";
            btnWarningCancel.Variant = ButtonVariant.Ghost;
            btnWarningCancel.Name = "btnWarningCancel";
            btnWarningCancel.TabIndex = 27;
            //
            // AdminSendWarningsView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "AdminSendWarningsView";
            tblRoot.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            cardFind.ResumeLayout(false);
            tblFind.ResumeLayout(false);
            cardWarning.ResumeLayout(false);
            tblWarning.ResumeLayout(false);
            pnlWarningReason.ResumeLayout(false);
            hostWarningReason.ResumeLayout(false);
            pnlWarningMessage.ResumeLayout(false);
            hostWarningMessage.ResumeLayout(false);
            flowFooterButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            cardFind.PerformLayout();
            tblFind.PerformLayout();
            cardWarning.PerformLayout();
            tblWarning.PerformLayout();
            pnlWarningReason.PerformLayout();
            hostWarningReason.PerformLayout();
            pnlWarningMessage.PerformLayout();
            hostWarningMessage.PerformLayout();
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
            errorProvider.SetIconAlignment(cmbWarningReason, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(cmbWarningReason, -50);
            errorProvider.SetIconAlignment(txtWarningMessage, ErrorIconAlignment.TopRight);
            errorProvider.SetIconPadding(txtWarningMessage, -20);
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
        private CardPanel cardWarning;
        private TableLayoutPanel tblWarning;
        private Label lblWarningCaption;
        private Panel pnlWarningReason;
        private CardPanel hostWarningReason;
        private ComboBox cmbWarningReason;
        private Label lblWarningReasonCaption;
        private Panel pnlWarningMessage;
        private CardPanel hostWarningMessage;
        private TextBox txtWarningMessage;
        private Label lblWarningMessageCaption;
        private Panel pnlWarningBotDivider;
        private FlowLayoutPanel flowFooterButtons;
        private ModernButton btnSendWarning;
        private ModernButton btnWarningCancel;
        private ErrorProvider errorProvider;
    }
}
