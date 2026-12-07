namespace Haimen_Hospital_System
{
    partial class PatientsSearchView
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
            ListViewItem itemRecent0 = new ListViewItem(new string[] { "Priya Nair", "1999-0412-7731", "03 Nov 2026", "Dr. Samir Haddad" }, -1);
            ListViewItem itemRecent1 = new ListViewItem(new string[] { "Tomas Berg", "1978-1130-2045", "29 Oct 2026", "Dr. Elena Rostova" }, -1);
            ListViewItem itemRecent2 = new ListViewItem(new string[] { "Lena Fischer", "1991-0602-8814", "21 Oct 2026", "Dr. Julian Mercer" }, -1);
            ListViewItem itemRecent3 = new ListViewItem(new string[] { "Omar Haddad", "1965-0924-3392", "14 Oct 2026", "Dr. Marcus Vance" }, -1);
            ListViewItem itemRecent4 = new ListViewItem(new string[] { "Chloe Martin", "2001-0218-5567", "02 Oct 2026", "Dr. Aisha Rahman" }, -1);
            components = new System.ComponentModel.Container();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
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
            cardSearch = new CardPanel();
            tblFind = new TableLayoutPanel();
            lblSearchCaption = new Label();
            lblNationalIdCaption = new Label();
            textNationalId = new RoundedInput();
            btnSearch = new ModernButton();
            identityBlockResult = new IdentityBlockView();
            flowActions = new FlowLayoutPanel();
            btnViewRecord = new ModernButton();
            toolTip1 = new ToolTip(components);
            tblRoot.SuspendLayout();
            tblHeader.SuspendLayout();
            flowHeader.SuspendLayout();
            cardSearch.SuspendLayout();
            tblFind.SuspendLayout();
            flowActions.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.Transparent;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 6;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(tblHeader, 0, 0);
            tblRoot.Controls.Add(pnldivider, 0, 1);
            tblRoot.Controls.Add(cardSearch, 0, 2);
            tblRoot.Controls.Add(identityBlockResult, 0, 3);
            tblRoot.Controls.Add(flowActions, 0, 4);
            tblRoot.Controls.Add(cardRecent, 0, 5);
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
            lblPageTitle.Text = "Search patient";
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
            lblPageSub.Text = "Find a patient by their national ID to see who they are.";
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
            // cardSearch
            //
            cardSearch.Dock = DockStyle.Fill;
            cardSearch.BackColor = Color.Transparent;
            cardSearch.Margin = new Padding(0, 8, 0, 0);
            cardSearch.Padding = new Padding(22, 16, 22, 20);
            cardSearch.Controls.Add(tblFind);
            cardSearch.Name = "cardSearch";
            cardSearch.TabIndex = 6;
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
            tblFind.Controls.Add(lblSearchCaption, 0, 0);
            tblFind.SetColumnSpan(lblSearchCaption, 2);
            tblFind.Controls.Add(lblNationalIdCaption, 0, 1);
            tblFind.Controls.Add(textNationalId, 0, 2);
            tblFind.Controls.Add(btnSearch, 1, 2);
            tblFind.Name = "tblFind";
            tblFind.TabIndex = 7;
            //
            // lblSearchCaption
            //
            lblSearchCaption.Anchor = AnchorStyles.Left;
            lblSearchCaption.AutoSize = true;
            lblSearchCaption.BackColor = Color.Transparent;
            lblSearchCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblSearchCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblSearchCaption.Margin = new Padding(0, 0, 0, 8);
            lblSearchCaption.Text = "Find a patient by national ID";
            lblSearchCaption.Name = "lblSearchCaption";
            lblSearchCaption.TabIndex = 8;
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
            // textNationalId
            //
            textNationalId.Dock = DockStyle.Fill;
            textNationalId.Margin = new Padding(0, 0, 12, 0);
            textNationalId.MinimumSize = new Size(60, 50);
            textNationalId.PlaceholderText = "ex: 1985-0819-4417";
            textNationalId.Size = new Size(240, 50);
            textNationalId.Name = "textNationalId";
            textNationalId.TabIndex = 10;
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
            // identityBlockResult
            //
            identityBlockResult.Dock = DockStyle.Fill;
            identityBlockResult.Margin = new Padding(0, 8, 0, 0);
            identityBlockResult.Size = new Size(980, 190);
            identityBlockResult.Name = "identityBlockResult";
            identityBlockResult.UserImage = Properties.Resources.Gemini_Generated_Image_5o38gp5o38gp5o38;
            identityBlockResult.TabIndex = 12;
            //
            // flowActions
            //
            flowActions.Dock = DockStyle.Fill;
            flowActions.BackColor = Color.Transparent;
            flowActions.FlowDirection = FlowDirection.RightToLeft;
            flowActions.Margin = new Padding(0, 0, 0, 0);
            flowActions.WrapContents = false;
            flowActions.Controls.Add(btnViewRecord);
            flowActions.Name = "flowActions";
            flowActions.TabIndex = 13;
            //
            // btnViewRecord
            //
            btnViewRecord.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnViewRecord.Margin = new Padding(0, 8, 6, 0);
            btnViewRecord.Size = new Size(150, 44);
            btnViewRecord.Text = "View record";
            btnViewRecord.Name = "btnViewRecord";
            btnViewRecord.TabIndex = 14;
            //
            // toolTip1
            //
            //
            // cardRecent
            //
            cardRecent.Dock = DockStyle.Fill;
            cardRecent.BackColor = Color.Transparent;
            cardRecent.Margin = new Padding(0, 8, 0, 0);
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
            lblRecentCaption.Text = "Recently viewed";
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
            lvRecent.Items.AddRange(new ListViewItem[] { itemRecent0, itemRecent1, itemRecent2, itemRecent3, itemRecent4 });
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
            colRecent2.Text = "Last visit";
            colRecent2.Width = 130;
            //
            // colRecent3
            //
            colRecent3.Text = "Doctor";
            colRecent3.Width = 190;
            //
            // PatientsSearchView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "PatientsSearchView";
            tblRoot.ResumeLayout(false);
            cardRecent.ResumeLayout(false);
            tblRecent.ResumeLayout(false);
            hostRecent.ResumeLayout(false);
            tblHeader.ResumeLayout(false);
            flowHeader.ResumeLayout(false);
            cardSearch.ResumeLayout(false);
            tblFind.ResumeLayout(false);
            flowActions.ResumeLayout(false);
            tblRoot.PerformLayout();
            tblHeader.PerformLayout();
            flowHeader.PerformLayout();
            cardSearch.PerformLayout();
            tblFind.PerformLayout();
            flowActions.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(textNationalId, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(textNationalId, -32);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private TableLayoutPanel tblHeader;
        private FlowLayoutPanel flowHeader;
        private Label lblPageTitle;
        private Label lblPageSub;
        private Panel pnldivider;
        private CardPanel cardSearch;
        private TableLayoutPanel tblFind;
        private Label lblSearchCaption;
        private Label lblNationalIdCaption;
        private RoundedInput textNationalId;
        private ModernButton btnSearch;
        private IdentityBlockView identityBlockResult;
        private FlowLayoutPanel flowActions;
        private ModernButton btnViewRecord;
        private ToolTip toolTip1;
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
