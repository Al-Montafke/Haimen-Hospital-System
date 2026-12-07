namespace Haimen_Hospital_System
{
    partial class RegisterPatientView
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
            ListViewItem itemRecent0 = new ListViewItem(new string[] { "Grace Liu", "1996-0807-1129", "10 Nov 2026", "Active" }, -1);
            ListViewItem itemRecent1 = new ListViewItem(new string[] { "Ivan Petrov", "1983-0315-7740", "09 Nov 2026", "Active" }, -1);
            ListViewItem itemRecent2 = new ListViewItem(new string[] { "Sofia Marino", "1999-1121-6403", "06 Nov 2026", "Awaiting email check" }, -1);
            ListViewItem itemRecent3 = new ListViewItem(new string[] { "Tomas Berg", "1978-1130-2045", "04 Nov 2026", "Active" }, -1);
            tblRoot = new TableLayoutPanel();
            cardRecent = new CardPanel();
            tblRecent = new TableLayoutPanel();
            lblRecentCaption = new Label();
            hostRecent = new CardPanel();
            lvRecent = new ListView();
            colRecent0 = new ColumnHeader();
            colRecent1 = new ColumnHeader();
            colRecent2 = new ColumnHeader();
            colRecent3 = new ColumnHeader();
            tblHeader = new TableLayoutPanel();
            flowHeader = new FlowLayoutPanel();
            lblPageTitle = new Label();
            lblPageSub = new Label();
            pnldivider = new Panel();
            cardRegister = new CardPanel();
            tblRegister = new TableLayoutPanel();
            lblRegisterCaption = new Label();
            lblNationalIdCaption = new Label();
            lblEmailCaption = new Label();
            txtNationalId = new RoundedInput();
            txtEmail = new RoundedInput();
            lblImportedCaption = new Label();
            identityBlockResult = new IdentityBlockView();
            pnlRegisterDivider = new Panel();
            flowFooterButtons = new FlowLayoutPanel();
            btnRegisterConfirm = new ModernButton();
            btnRegisterCancel = new ModernButton();
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            cardRegister.SuspendLayout();
            tblRegister.SuspendLayout();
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
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(cardRegister, 0, 2);
            tblRoot.Controls.Add(lblImportedCaption, 0, 3);
            tblRoot.Controls.Add(identityBlockResult, 0, 4);
            tblRoot.Controls.Add(cardRecent, 0, 5);
            tblRoot.Controls.Add(pnlRegisterDivider, 0, 6);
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
            lblPageTitle.Text = "Register patient";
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
            lblPageSub.Text = "Add a new patient with their national ID and email.";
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
            // cardRegister
            //
            cardRegister.Dock = DockStyle.Fill;
            cardRegister.BackColor = Color.Transparent;
            cardRegister.Margin = new Padding(0, 8, 0, 0);
            cardRegister.Padding = new Padding(22, 16, 22, 20);
            cardRegister.Controls.Add(tblRegister);
            cardRegister.Name = "cardRegister";
            cardRegister.TabIndex = 6;
            //
            // tblRegister
            //
            tblRegister.Dock = DockStyle.Fill;
            tblRegister.BackColor = Color.Transparent;
            tblRegister.Margin = new Padding(0, 0, 0, 0);
            tblRegister.ColumnCount = 2;
            tblRegister.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRegister.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRegister.RowCount = 3;
            tblRegister.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblRegister.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tblRegister.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRegister.Controls.Add(lblRegisterCaption, 0, 0);
            tblRegister.SetColumnSpan(lblRegisterCaption, 2);
            tblRegister.Controls.Add(lblNationalIdCaption, 0, 1);
            tblRegister.Controls.Add(lblEmailCaption, 1, 1);
            tblRegister.Controls.Add(txtNationalId, 0, 2);
            tblRegister.Controls.Add(txtEmail, 1, 2);
            tblRegister.Name = "tblRegister";
            tblRegister.TabIndex = 7;
            //
            // lblRegisterCaption
            //
            lblRegisterCaption.Anchor = AnchorStyles.Left;
            lblRegisterCaption.AutoSize = true;
            lblRegisterCaption.BackColor = Color.Transparent;
            lblRegisterCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRegisterCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRegisterCaption.Margin = new Padding(0, 0, 0, 8);
            lblRegisterCaption.Text = "Register a new patient";
            lblRegisterCaption.Name = "lblRegisterCaption";
            lblRegisterCaption.TabIndex = 8;
            //
            // lblNationalIdCaption
            //
            lblNationalIdCaption.Anchor = AnchorStyles.Left;
            lblNationalIdCaption.AutoSize = true;
            lblNationalIdCaption.BackColor = Color.Transparent;
            lblNationalIdCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblNationalIdCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblNationalIdCaption.Margin = new Padding(4, 0, 0, 0);
            lblNationalIdCaption.Text = "NATIONAL ID";
            lblNationalIdCaption.Name = "lblNationalIdCaption";
            lblNationalIdCaption.TabIndex = 9;
            //
            // lblEmailCaption
            //
            lblEmailCaption.Anchor = AnchorStyles.Left;
            lblEmailCaption.AutoSize = true;
            lblEmailCaption.BackColor = Color.Transparent;
            lblEmailCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblEmailCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblEmailCaption.Margin = new Padding(16, 0, 0, 0);
            lblEmailCaption.Text = "EMAIL";
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.TabIndex = 10;
            //
            // txtNationalId
            //
            txtNationalId.Dock = DockStyle.Fill;
            txtNationalId.Margin = new Padding(0, 0, 12, 0);
            txtNationalId.MinimumSize = new Size(60, 50);
            txtNationalId.PlaceholderText = "ex: 1985-0819-4417";
            txtNationalId.Size = new Size(240, 50);
            txtNationalId.Name = "txtNationalId";
            txtNationalId.TabIndex = 11;
            //
            // txtEmail
            //
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Margin = new Padding(4, 0, 0, 0);
            txtEmail.MinimumSize = new Size(60, 50);
            txtEmail.PlaceholderText = "e.g.: example@gmail.com";
            txtEmail.Size = new Size(240, 50);
            txtEmail.Name = "txtEmail";
            txtEmail.TabIndex = 12;
            //
            // lblImportedCaption
            //
            lblImportedCaption.Anchor = AnchorStyles.Left;
            lblImportedCaption.AutoSize = true;
            lblImportedCaption.BackColor = Color.Transparent;
            lblImportedCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblImportedCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblImportedCaption.Margin = new Padding(2, 0, 0, 0);
            lblImportedCaption.Text = "Imported from the National Registry";
            lblImportedCaption.Name = "lblImportedCaption";
            lblImportedCaption.TabIndex = 13;
            //
            // identityBlockResult
            //
            identityBlockResult.Dock = DockStyle.Fill;
            identityBlockResult.Margin = new Padding(0, 8, 0, 0);
            identityBlockResult.Size = new Size(980, 190);
            identityBlockResult.Name = "identityBlockResult";
            identityBlockResult.TabIndex = 14;
            //
            // pnlRegisterDivider
            //
            pnlRegisterDivider.Dock = DockStyle.Fill;
            pnlRegisterDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlRegisterDivider.Margin = new Padding(0, 0, 0, 0);
            pnlRegisterDivider.Size = new Size(100, 1);
            pnlRegisterDivider.Name = "pnlRegisterDivider";
            pnlRegisterDivider.TabIndex = 15;
            //
            // flowFooterButtons
            //
            flowFooterButtons.Dock = DockStyle.Fill;
            flowFooterButtons.BackColor = Color.Transparent;
            flowFooterButtons.FlowDirection = FlowDirection.RightToLeft;
            flowFooterButtons.Margin = new Padding(0, 0, 0, 0);
            flowFooterButtons.WrapContents = false;
            flowFooterButtons.Controls.Add(btnRegisterConfirm);
            flowFooterButtons.Controls.Add(btnRegisterCancel);
            flowFooterButtons.Name = "flowFooterButtons";
            flowFooterButtons.TabIndex = 16;
            //
            // btnRegisterConfirm
            //
            btnRegisterConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRegisterConfirm.Margin = new Padding(8, 10, 6, 0);
            btnRegisterConfirm.Size = new Size(170, 44);
            btnRegisterConfirm.Text = "Register patient";
            btnRegisterConfirm.Name = "btnRegisterConfirm";
            btnRegisterConfirm.TabIndex = 17;
            //
            // btnRegisterCancel
            //
            btnRegisterCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnRegisterCancel.Margin = new Padding(8, 10, 6, 0);
            btnRegisterCancel.Size = new Size(110, 44);
            btnRegisterCancel.Text = "Cancel";
            btnRegisterCancel.Variant = ButtonVariant.Ghost;
            btnRegisterCancel.Name = "btnRegisterCancel";
            btnRegisterCancel.TabIndex = 18;
            //
            // cardRecent
            //
            cardRecent.Dock = DockStyle.Fill;
            cardRecent.BackColor = Color.Transparent;
            cardRecent.Margin = new Padding(0, 12, 0, 0);
            cardRecent.Padding = new Padding(20, 14, 20, 16);
            cardRecent.Controls.Add(tblRecent);
            cardRecent.Name = "cardRecent";
            cardRecent.TabIndex = 1060;
            //
            // tblRecent
            //
            tblRecent.Dock = DockStyle.Fill;
            tblRecent.BackColor = Color.Transparent;
            tblRecent.Margin = new Padding(0, 0, 0, 0);
            tblRecent.ColumnCount = 1;
            tblRecent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRecent.RowCount = 2;
            tblRecent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblRecent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRecent.Controls.Add(lblRecentCaption, 0, 0);
            tblRecent.Controls.Add(hostRecent, 0, 1);
            tblRecent.Name = "tblRecent";
            tblRecent.TabIndex = 1061;
            //
            // lblRecentCaption
            //
            lblRecentCaption.Anchor = AnchorStyles.Left;
            lblRecentCaption.AutoSize = true;
            lblRecentCaption.BackColor = Color.Transparent;
            lblRecentCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRecentCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRecentCaption.Margin = new Padding(0, 0, 0, 8);
            lblRecentCaption.Text = "Recently registered";
            lblRecentCaption.Name = "lblRecentCaption";
            lblRecentCaption.TabIndex = 1062;
            //
            // hostRecent
            //
            hostRecent.Dock = DockStyle.Fill;
            hostRecent.BackColor = Color.Transparent;
            hostRecent.BorderColor = Color.FromArgb(236, 229, 220);
            hostRecent.CardColor = Color.White;
            hostRecent.Margin = new Padding(0, 0, 0, 0);
            hostRecent.Padding = new Padding(6, 6, 6, 6);
            hostRecent.Radius = 11;
            hostRecent.Shadow = false;
            hostRecent.Controls.Add(lvRecent);
            hostRecent.Name = "hostRecent";
            hostRecent.TabIndex = 1063;
            //
            // lvRecent
            //
            lvRecent.Columns.AddRange(new ColumnHeader[] { colRecent0, colRecent1, colRecent2, colRecent3 });
            lvRecent.Dock = DockStyle.Fill;
            lvRecent.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvRecent.FullRowSelect = true;
            lvRecent.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvRecent.Items.AddRange(new ListViewItem[] { itemRecent0, itemRecent1, itemRecent2, itemRecent3 });
            lvRecent.UseCompatibleStateImageBehavior = false;
            lvRecent.View = View.Details;
            lvRecent.Name = "lvRecent";
            lvRecent.TabIndex = 1064;
            //
            // colRecent0
            //
            colRecent0.Text = "Patient";
            colRecent0.Width = 210;
            //
            // colRecent1
            //
            colRecent1.Text = "National ID";
            colRecent1.Width = 190;
            //
            // colRecent2
            //
            colRecent2.Text = "Registered";
            colRecent2.Width = 130;
            //
            // colRecent3
            //
            colRecent3.Text = "Status";
            colRecent3.Width = 190;
            //
            // RegisterPatientView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "RegisterPatientView";
            tblRoot.ResumeLayout(false);
            cardRecent.ResumeLayout(false);
            tblRecent.ResumeLayout(false);
            hostRecent.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            cardRegister.ResumeLayout(false);
            tblRegister.ResumeLayout(false);
            flowFooterButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            cardRegister.PerformLayout();
            tblRegister.PerformLayout();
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
            errorProvider.SetIconAlignment(txtEmail, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtEmail, -32);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblHeader;
        private FlowLayoutPanel flowHeader;
        private Label lblPageTitle;
        private Label lblPageSub;
        private Panel pnldivider;
        private CardPanel cardRegister;
        private TableLayoutPanel tblRegister;
        private Label lblRegisterCaption;
        private Label lblNationalIdCaption;
        private Label lblEmailCaption;
        private RoundedInput txtNationalId;
        private RoundedInput txtEmail;
        private Label lblImportedCaption;
        private IdentityBlockView identityBlockResult;
        private Panel pnlRegisterDivider;
        private FlowLayoutPanel flowFooterButtons;
        private ModernButton btnRegisterConfirm;
        private ModernButton btnRegisterCancel;
        private CardPanel cardRecent;
        private TableLayoutPanel tblRecent;
        private Label lblRecentCaption;
        private CardPanel hostRecent;
        private ListView lvRecent;
        private ColumnHeader colRecent0;
        private ColumnHeader colRecent1;
        private ColumnHeader colRecent2;
        private ColumnHeader colRecent3;
        private ErrorProvider errorProvider;
    }
}
