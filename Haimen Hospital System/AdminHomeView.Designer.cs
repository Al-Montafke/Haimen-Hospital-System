namespace Haimen_Hospital_System
{
    partial class AdminHomeView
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
            ListViewItem listViewItem10 = new ListViewItem(new string[] { "Out-Of-Date Document", "02 Nov", "Priya Nair" }, -1);
            ListViewItem listViewItem11 = new ListViewItem(new string[] { "Wrong data provided", "04 Nov", "Tomas Berg" }, -1);
            ListViewItem listViewItem12 = new ListViewItem(new string[] { "Missing information required", "06 Nov", "Lena Fischer" }, -1);
            ListViewItem listViewItem13 = new ListViewItem(new string[] { "Updated insurance details", "12 Nov", "Pending" }, -1);
            ListViewItem listViewItem14 = new ListViewItem(new string[] { "Proof of address", "15 Nov", "Received" }, -1);
            ListViewItem listViewItem15 = new ListViewItem(new string[] { "Vaccination history", "05 Nov", "Overdue" }, -1);
            ListViewItem listViewItem16 = new ListViewItem(new string[] { "Calendar will not load", "03 Nov", "Open" }, -1);
            ListViewItem listViewItem17 = new ListViewItem(new string[] { "File name shows blank", "05 Nov", "In progress" }, -1);
            ListViewItem listViewItem18 = new ListViewItem(new string[] { "Reset button unresponsive", "07 Nov", "Resolved" }, -1);
            tblRoot = new TableLayoutPanel();
            pnlHomeHeader = new Panel();
            flowHomeHeader = new FlowLayoutPanel();
            lblHomeHeader = new Label();
            lblHomeSub = new Label();
            tblStats = new TableLayoutPanel();
            tileWarnings = new CardPanel();
            lblStatWarnings = new Label();
            lblStatWarningsCaption = new Label();
            lblStatWarningsHint = new Label();
            tileRequests = new CardPanel();
            lblStatRequests = new Label();
            lblStatRequestsCaption = new Label();
            lblStatRequestsHint = new Label();
            tileBugs = new CardPanel();
            lblStatBugs = new Label();
            lblStatBugsCaption = new Label();
            lblStatBugsHint = new Label();
            tileUsers = new CardPanel();
            lblStatUsers = new Label();
            lblStatUsersCaption = new Label();
            lblStatUsersHint = new Label();
            identityBlockHome = new IdentityBlockView();
            tblLists = new TableLayoutPanel();
            cardWarnings = new CardPanel();
            tblWarnings = new TableLayoutPanel();
            lblWarningsCaption = new Label();
            hostWarnings = new CardPanel();
            lvWarnings = new ListView();
            cardRequests = new CardPanel();
            tblRequests = new TableLayoutPanel();
            lblRequestsCaption = new Label();
            hostRequests = new CardPanel();
            lvRequests = new ListView();
            cardReports = new CardPanel();
            tblReports = new TableLayoutPanel();
            lblReportsCaption = new Label();
            hostReports = new CardPanel();
            lvBugReports = new ListView();
            colWarningReason = new ColumnHeader();
            colWarningSent = new ColumnHeader();
            colWarningMessage = new ColumnHeader();
            colRequestSubject = new ColumnHeader();
            colRequestDue = new ColumnHeader();
            colRequestStatus = new ColumnHeader();
            colBugDescription = new ColumnHeader();
            colBugReported = new ColumnHeader();
            colBugStatus = new ColumnHeader();
            tblRoot.SuspendLayout();
            pnlHomeHeader.SuspendLayout();
            flowHomeHeader.SuspendLayout();
            tblStats.SuspendLayout();
            tileWarnings.SuspendLayout();
            tileRequests.SuspendLayout();
            tileBugs.SuspendLayout();
            tileUsers.SuspendLayout();
            tblLists.SuspendLayout();
            cardWarnings.SuspendLayout();
            tblWarnings.SuspendLayout();
            hostWarnings.SuspendLayout();
            cardRequests.SuspendLayout();
            tblRequests.SuspendLayout();
            hostRequests.SuspendLayout();
            cardReports.SuspendLayout();
            tblReports.SuspendLayout();
            hostReports.SuspendLayout();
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
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(pnlHomeHeader, 0, 0);
            tblRoot.Controls.Add(tblStats, 0, 1);
            tblRoot.Controls.Add(identityBlockHome, 0, 2);
            tblRoot.Controls.Add(tblLists, 0, 3);
            tblRoot.Name = "tblRoot";
            tblRoot.TabIndex = 0;
            //
            // pnlHomeHeader
            //
            pnlHomeHeader.Dock = DockStyle.Fill;
            pnlHomeHeader.BackColor = Color.Transparent;
            pnlHomeHeader.Margin = new Padding(0, 0, 0, 0);
            pnlHomeHeader.Controls.Add(flowHomeHeader);
            pnlHomeHeader.Name = "pnlHomeHeader";
            pnlHomeHeader.TabIndex = 1;
            //
            // flowHomeHeader
            //
            flowHomeHeader.Dock = DockStyle.Fill;
            flowHomeHeader.BackColor = Color.Transparent;
            flowHomeHeader.FlowDirection = FlowDirection.TopDown;
            flowHomeHeader.Margin = new Padding(0, 0, 0, 0);
            flowHomeHeader.WrapContents = false;
            flowHomeHeader.Controls.Add(lblHomeHeader);
            flowHomeHeader.Controls.Add(lblHomeSub);
            flowHomeHeader.Name = "flowHomeHeader";
            flowHomeHeader.TabIndex = 2;
            //
            // lblHomeHeader
            //
            lblHomeHeader.AutoSize = true;
            lblHomeHeader.BackColor = Color.Transparent;
            lblHomeHeader.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblHomeHeader.ForeColor = Color.FromArgb(43, 45, 66);
            lblHomeHeader.Margin = new Padding(0, 0, 0, 2);
            lblHomeHeader.Text = "Admin overview";
            lblHomeHeader.Name = "lblHomeHeader";
            lblHomeHeader.TabIndex = 3;
            //
            // lblHomeSub
            //
            lblHomeSub.AutoSize = true;
            lblHomeSub.BackColor = Color.Transparent;
            lblHomeSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblHomeSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblHomeSub.Margin = new Padding(2, 0, 0, 0);
            lblHomeSub.Text = "A quick look at what needs attention.";
            lblHomeSub.Name = "lblHomeSub";
            lblHomeSub.TabIndex = 4;
            //
            // tblStats
            //
            tblStats.Dock = DockStyle.Fill;
            tblStats.BackColor = Color.Transparent;
            tblStats.Margin = new Padding(0, 8, 0, 0);
            tblStats.ColumnCount = 4;
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.RowCount = 1;
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblStats.Controls.Add(tileWarnings, 0, 0);
            tblStats.Controls.Add(tileRequests, 1, 0);
            tblStats.Controls.Add(tileBugs, 2, 0);
            tblStats.Controls.Add(tileUsers, 3, 0);
            tblStats.Name = "tblStats";
            tblStats.TabIndex = 5;
            //
            // tileWarnings
            //
            tileWarnings.Dock = DockStyle.Fill;
            tileWarnings.BackColor = Color.Transparent;
            tileWarnings.Margin = new Padding(0, 0, 4, 0);
            tileWarnings.Padding = new Padding(20, 12, 14, 16);
            tileWarnings.Controls.Add(lblStatWarnings);
            tileWarnings.Controls.Add(lblStatWarningsCaption);
            tileWarnings.Controls.Add(lblStatWarningsHint);
            tileWarnings.Name = "tileWarnings";
            tileWarnings.TabIndex = 6;
            //
            // lblStatWarnings
            //
            lblStatWarnings.BackColor = Color.Transparent;
            lblStatWarnings.Dock = DockStyle.Fill;
            lblStatWarnings.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatWarnings.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatWarnings.Text = "3";
            lblStatWarnings.TextAlign = ContentAlignment.MiddleLeft;
            lblStatWarnings.Name = "lblStatWarnings";
            lblStatWarnings.TabIndex = 7;
            //
            // lblStatWarningsCaption
            //
            lblStatWarningsCaption.Dock = DockStyle.Top;
            lblStatWarningsCaption.BackColor = Color.Transparent;
            lblStatWarningsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatWarningsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatWarningsCaption.Size = new Size(100, 20);
            lblStatWarningsCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatWarningsCaption.Text = "WARNINGS SENT";
            lblStatWarningsCaption.Name = "lblStatWarningsCaption";
            lblStatWarningsCaption.TabIndex = 8;
            //
            // lblStatWarningsHint
            //
            lblStatWarningsHint.Dock = DockStyle.Bottom;
            lblStatWarningsHint.BackColor = Color.Transparent;
            lblStatWarningsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatWarningsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatWarningsHint.Size = new Size(100, 20);
            lblStatWarningsHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatWarningsHint.Text = "Sent to users";
            lblStatWarningsHint.Name = "lblStatWarningsHint";
            lblStatWarningsHint.TabIndex = 9;
            //
            // tileRequests
            //
            tileRequests.Dock = DockStyle.Fill;
            tileRequests.BackColor = Color.Transparent;
            tileRequests.Margin = new Padding(0, 0, 4, 0);
            tileRequests.Padding = new Padding(20, 12, 14, 16);
            tileRequests.Controls.Add(lblStatRequests);
            tileRequests.Controls.Add(lblStatRequestsCaption);
            tileRequests.Controls.Add(lblStatRequestsHint);
            tileRequests.Name = "tileRequests";
            tileRequests.TabIndex = 10;
            //
            // lblStatRequests
            //
            lblStatRequests.BackColor = Color.Transparent;
            lblStatRequests.Dock = DockStyle.Fill;
            lblStatRequests.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatRequests.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatRequests.Text = "3";
            lblStatRequests.TextAlign = ContentAlignment.MiddleLeft;
            lblStatRequests.Name = "lblStatRequests";
            lblStatRequests.TabIndex = 11;
            //
            // lblStatRequestsCaption
            //
            lblStatRequestsCaption.Dock = DockStyle.Top;
            lblStatRequestsCaption.BackColor = Color.Transparent;
            lblStatRequestsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatRequestsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRequestsCaption.Size = new Size(100, 20);
            lblStatRequestsCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatRequestsCaption.Text = "INFO REQUESTS";
            lblStatRequestsCaption.Name = "lblStatRequestsCaption";
            lblStatRequestsCaption.TabIndex = 12;
            //
            // lblStatRequestsHint
            //
            lblStatRequestsHint.Dock = DockStyle.Bottom;
            lblStatRequestsHint.BackColor = Color.Transparent;
            lblStatRequestsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatRequestsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRequestsHint.Size = new Size(100, 20);
            lblStatRequestsHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatRequestsHint.Text = "Waiting on users";
            lblStatRequestsHint.Name = "lblStatRequestsHint";
            lblStatRequestsHint.TabIndex = 13;
            //
            // tileBugs
            //
            tileBugs.Dock = DockStyle.Fill;
            tileBugs.BackColor = Color.Transparent;
            tileBugs.Margin = new Padding(0, 0, 4, 0);
            tileBugs.Padding = new Padding(20, 12, 14, 16);
            tileBugs.Controls.Add(lblStatBugs);
            tileBugs.Controls.Add(lblStatBugsCaption);
            tileBugs.Controls.Add(lblStatBugsHint);
            tileBugs.Name = "tileBugs";
            tileBugs.TabIndex = 14;
            //
            // lblStatBugs
            //
            lblStatBugs.BackColor = Color.Transparent;
            lblStatBugs.Dock = DockStyle.Fill;
            lblStatBugs.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatBugs.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatBugs.Text = "3";
            lblStatBugs.TextAlign = ContentAlignment.MiddleLeft;
            lblStatBugs.Name = "lblStatBugs";
            lblStatBugs.TabIndex = 15;
            //
            // lblStatBugsCaption
            //
            lblStatBugsCaption.Dock = DockStyle.Top;
            lblStatBugsCaption.BackColor = Color.Transparent;
            lblStatBugsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatBugsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatBugsCaption.Size = new Size(100, 20);
            lblStatBugsCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatBugsCaption.Text = "BUG REPORTS";
            lblStatBugsCaption.Name = "lblStatBugsCaption";
            lblStatBugsCaption.TabIndex = 16;
            //
            // lblStatBugsHint
            //
            lblStatBugsHint.Dock = DockStyle.Bottom;
            lblStatBugsHint.BackColor = Color.Transparent;
            lblStatBugsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatBugsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatBugsHint.Size = new Size(100, 20);
            lblStatBugsHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatBugsHint.Text = "From the team";
            lblStatBugsHint.Name = "lblStatBugsHint";
            lblStatBugsHint.TabIndex = 17;
            //
            // tileUsers
            //
            tileUsers.Dock = DockStyle.Fill;
            tileUsers.BackColor = Color.Transparent;
            tileUsers.Margin = new Padding(0, 0, 4, 0);
            tileUsers.Padding = new Padding(20, 12, 14, 16);
            tileUsers.Controls.Add(lblStatUsers);
            tileUsers.Controls.Add(lblStatUsersCaption);
            tileUsers.Controls.Add(lblStatUsersHint);
            tileUsers.Name = "tileUsers";
            tileUsers.TabIndex = 18;
            //
            // lblStatUsers
            //
            lblStatUsers.BackColor = Color.Transparent;
            lblStatUsers.Dock = DockStyle.Fill;
            lblStatUsers.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatUsers.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatUsers.Text = "48";
            lblStatUsers.TextAlign = ContentAlignment.MiddleLeft;
            lblStatUsers.Name = "lblStatUsers";
            lblStatUsers.TabIndex = 19;
            //
            // lblStatUsersCaption
            //
            lblStatUsersCaption.Dock = DockStyle.Top;
            lblStatUsersCaption.BackColor = Color.Transparent;
            lblStatUsersCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatUsersCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatUsersCaption.Size = new Size(100, 20);
            lblStatUsersCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatUsersCaption.Text = "ACTIVE TODAY";
            lblStatUsersCaption.Name = "lblStatUsersCaption";
            lblStatUsersCaption.TabIndex = 20;
            //
            // lblStatUsersHint
            //
            lblStatUsersHint.Dock = DockStyle.Bottom;
            lblStatUsersHint.BackColor = Color.Transparent;
            lblStatUsersHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatUsersHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatUsersHint.Size = new Size(100, 20);
            lblStatUsersHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatUsersHint.Text = "Signed in this week";
            lblStatUsersHint.Name = "lblStatUsersHint";
            lblStatUsersHint.TabIndex = 21;
            //
            // identityBlockHome
            //
            identityBlockHome.Dock = DockStyle.Fill;
            identityBlockHome.Margin = new Padding(0, 8, 0, 0);
            identityBlockHome.Size = new Size(980, 190);
            identityBlockHome.Name = "identityBlockHome";
            identityBlockHome.TabIndex = 22;
            //
            // tblLists
            //
            tblLists.Dock = DockStyle.Fill;
            tblLists.BackColor = Color.Transparent;
            tblLists.Margin = new Padding(0, 4, 0, 0);
            tblLists.Size = new Size(1324, 300);
            tblLists.ColumnCount = 3;
            tblLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tblLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tblLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tblLists.RowCount = 1;
            tblLists.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLists.Controls.Add(cardWarnings, 0, 0);
            tblLists.Controls.Add(cardRequests, 1, 0);
            tblLists.Controls.Add(cardReports, 2, 0);
            tblLists.Name = "tblLists";
            tblLists.TabIndex = 23;
            //
            // cardWarnings
            //
            cardWarnings.Dock = DockStyle.Fill;
            cardWarnings.BackColor = Color.Transparent;
            cardWarnings.Margin = new Padding(0, 0, 4, 0);
            cardWarnings.Padding = new Padding(18, 14, 18, 18);
            cardWarnings.Controls.Add(tblWarnings);
            cardWarnings.Name = "cardWarnings";
            cardWarnings.TabIndex = 24;
            //
            // tblWarnings
            //
            tblWarnings.Dock = DockStyle.Fill;
            tblWarnings.BackColor = Color.Transparent;
            tblWarnings.Margin = new Padding(0, 0, 0, 0);
            tblWarnings.ColumnCount = 1;
            tblWarnings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblWarnings.RowCount = 2;
            tblWarnings.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblWarnings.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblWarnings.Controls.Add(lblWarningsCaption, 0, 0);
            tblWarnings.Controls.Add(hostWarnings, 0, 1);
            tblWarnings.Name = "tblWarnings";
            tblWarnings.TabIndex = 25;
            //
            // lblWarningsCaption
            //
            lblWarningsCaption.Anchor = AnchorStyles.Left;
            lblWarningsCaption.AutoSize = true;
            lblWarningsCaption.BackColor = Color.Transparent;
            lblWarningsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblWarningsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblWarningsCaption.Margin = new Padding(0, 0, 0, 8);
            lblWarningsCaption.Text = "Warnings sent";
            lblWarningsCaption.Name = "lblWarningsCaption";
            lblWarningsCaption.TabIndex = 26;
            //
            // hostWarnings
            //
            hostWarnings.Dock = DockStyle.Fill;
            hostWarnings.BackColor = Color.Transparent;
            hostWarnings.BorderColor = Color.FromArgb(236, 229, 220);
            hostWarnings.CardColor = Color.White;
            hostWarnings.Margin = new Padding(0, 0, 0, 0);
            hostWarnings.Radius = 11;
            hostWarnings.Shadow = false;
            hostWarnings.Padding = new Padding(6, 6, 6, 6);
            hostWarnings.Controls.Add(lvWarnings);
            hostWarnings.Name = "hostWarnings";
            hostWarnings.TabIndex = 27;
            //
            // lvWarnings
            //
            lvWarnings.Columns.AddRange(new ColumnHeader[] { colWarningReason, colWarningSent, colWarningMessage });
            lvWarnings.Dock = DockStyle.Fill;
            lvWarnings.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvWarnings.FullRowSelect = true;
            lvWarnings.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvWarnings.Items.AddRange(new ListViewItem[] { listViewItem10, listViewItem11, listViewItem12 });
            lvWarnings.UseCompatibleStateImageBehavior = false;
            lvWarnings.View = View.Details;
            lvWarnings.Name = "lvWarnings";
            lvWarnings.TabIndex = 28;
            //
            // cardRequests
            //
            cardRequests.Dock = DockStyle.Fill;
            cardRequests.BackColor = Color.Transparent;
            cardRequests.Margin = new Padding(4, 0, 4, 0);
            cardRequests.Padding = new Padding(18, 14, 18, 18);
            cardRequests.Controls.Add(tblRequests);
            cardRequests.Name = "cardRequests";
            cardRequests.TabIndex = 29;
            //
            // tblRequests
            //
            tblRequests.Dock = DockStyle.Fill;
            tblRequests.BackColor = Color.Transparent;
            tblRequests.Margin = new Padding(0, 0, 0, 0);
            tblRequests.ColumnCount = 1;
            tblRequests.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRequests.RowCount = 2;
            tblRequests.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblRequests.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRequests.Controls.Add(lblRequestsCaption, 0, 0);
            tblRequests.Controls.Add(hostRequests, 0, 1);
            tblRequests.Name = "tblRequests";
            tblRequests.TabIndex = 30;
            //
            // lblRequestsCaption
            //
            lblRequestsCaption.Anchor = AnchorStyles.Left;
            lblRequestsCaption.AutoSize = true;
            lblRequestsCaption.BackColor = Color.Transparent;
            lblRequestsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRequestsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRequestsCaption.Margin = new Padding(0, 0, 0, 8);
            lblRequestsCaption.Text = "Information requests";
            lblRequestsCaption.Name = "lblRequestsCaption";
            lblRequestsCaption.TabIndex = 31;
            //
            // hostRequests
            //
            hostRequests.Dock = DockStyle.Fill;
            hostRequests.BackColor = Color.Transparent;
            hostRequests.BorderColor = Color.FromArgb(236, 229, 220);
            hostRequests.CardColor = Color.White;
            hostRequests.Margin = new Padding(0, 0, 0, 0);
            hostRequests.Radius = 11;
            hostRequests.Shadow = false;
            hostRequests.Padding = new Padding(6, 6, 6, 6);
            hostRequests.Controls.Add(lvRequests);
            hostRequests.Name = "hostRequests";
            hostRequests.TabIndex = 32;
            //
            // lvRequests
            //
            lvRequests.Columns.AddRange(new ColumnHeader[] { colRequestSubject, colRequestDue, colRequestStatus });
            lvRequests.Dock = DockStyle.Fill;
            lvRequests.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvRequests.FullRowSelect = true;
            lvRequests.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvRequests.Items.AddRange(new ListViewItem[] { listViewItem13, listViewItem14, listViewItem15 });
            lvRequests.UseCompatibleStateImageBehavior = false;
            lvRequests.View = View.Details;
            lvRequests.Name = "lvRequests";
            lvRequests.TabIndex = 33;
            //
            // cardReports
            //
            cardReports.Dock = DockStyle.Fill;
            cardReports.BackColor = Color.Transparent;
            cardReports.Margin = new Padding(4, 0, 0, 0);
            cardReports.Padding = new Padding(18, 14, 18, 18);
            cardReports.Controls.Add(tblReports);
            cardReports.Name = "cardReports";
            cardReports.TabIndex = 34;
            //
            // tblReports
            //
            tblReports.Dock = DockStyle.Fill;
            tblReports.BackColor = Color.Transparent;
            tblReports.Margin = new Padding(0, 0, 0, 0);
            tblReports.ColumnCount = 1;
            tblReports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblReports.RowCount = 2;
            tblReports.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblReports.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblReports.Controls.Add(lblReportsCaption, 0, 0);
            tblReports.Controls.Add(hostReports, 0, 1);
            tblReports.Name = "tblReports";
            tblReports.TabIndex = 35;
            //
            // lblReportsCaption
            //
            lblReportsCaption.Anchor = AnchorStyles.Left;
            lblReportsCaption.AutoSize = true;
            lblReportsCaption.BackColor = Color.Transparent;
            lblReportsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblReportsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblReportsCaption.Margin = new Padding(0, 0, 0, 8);
            lblReportsCaption.Text = "Bug reports";
            lblReportsCaption.Name = "lblReportsCaption";
            lblReportsCaption.TabIndex = 36;
            //
            // hostReports
            //
            hostReports.Dock = DockStyle.Fill;
            hostReports.BackColor = Color.Transparent;
            hostReports.BorderColor = Color.FromArgb(236, 229, 220);
            hostReports.CardColor = Color.White;
            hostReports.Margin = new Padding(0, 0, 0, 0);
            hostReports.Radius = 11;
            hostReports.Shadow = false;
            hostReports.Padding = new Padding(6, 6, 6, 6);
            hostReports.Controls.Add(lvBugReports);
            hostReports.Name = "hostReports";
            hostReports.TabIndex = 37;
            //
            // lvBugReports
            //
            lvBugReports.Columns.AddRange(new ColumnHeader[] { colBugDescription, colBugReported, colBugStatus });
            lvBugReports.Dock = DockStyle.Fill;
            lvBugReports.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvBugReports.FullRowSelect = true;
            lvBugReports.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvBugReports.Items.AddRange(new ListViewItem[] { listViewItem16, listViewItem17, listViewItem18 });
            lvBugReports.UseCompatibleStateImageBehavior = false;
            lvBugReports.View = View.Details;
            lvBugReports.Name = "lvBugReports";
            lvBugReports.TabIndex = 38;
            //
            // colWarningReason
            //
            colWarningReason.Text = "Reason";
            colWarningReason.Width = 210;
            //
            // colWarningSent
            //
            colWarningSent.Text = "Sent";
            colWarningSent.Width = 80;
            //
            // colWarningMessage
            //
            colWarningMessage.Text = "Sent to";
            colWarningMessage.Width = 115;
            //
            // colRequestSubject
            //
            colRequestSubject.Text = "Subject";
            colRequestSubject.Width = 190;
            //
            // colRequestDue
            //
            colRequestDue.Text = "Due";
            colRequestDue.Width = 80;
            //
            // colRequestStatus
            //
            colRequestStatus.Text = "Status";
            colRequestStatus.Width = 85;
            //
            // colBugDescription
            //
            colBugDescription.Text = "Description";
            colBugDescription.Width = 190;
            //
            // colBugReported
            //
            colBugReported.Text = "Reported";
            colBugReported.Width = 80;
            //
            // colBugStatus
            //
            colBugStatus.Text = "Status";
            colBugStatus.Width = 90;
            //
            // AdminHomeView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "AdminHomeView";
            tblRoot.ResumeLayout(false);
            pnlHomeHeader.ResumeLayout(false);
            flowHomeHeader.ResumeLayout(false);
            tblStats.ResumeLayout(false);
            tileWarnings.ResumeLayout(false);
            tileRequests.ResumeLayout(false);
            tileBugs.ResumeLayout(false);
            tileUsers.ResumeLayout(false);
            tblLists.ResumeLayout(false);
            cardWarnings.ResumeLayout(false);
            tblWarnings.ResumeLayout(false);
            hostWarnings.ResumeLayout(false);
            cardRequests.ResumeLayout(false);
            tblRequests.ResumeLayout(false);
            hostRequests.ResumeLayout(false);
            cardReports.ResumeLayout(false);
            tblReports.ResumeLayout(false);
            hostReports.ResumeLayout(false);
            tblRoot.PerformLayout();
            pnlHomeHeader.PerformLayout();
            flowHomeHeader.PerformLayout();
            tblStats.PerformLayout();
            tileWarnings.PerformLayout();
            tileRequests.PerformLayout();
            tileBugs.PerformLayout();
            tileUsers.PerformLayout();
            tblLists.PerformLayout();
            cardWarnings.PerformLayout();
            tblWarnings.PerformLayout();
            hostWarnings.PerformLayout();
            cardRequests.PerformLayout();
            tblRequests.PerformLayout();
            hostRequests.PerformLayout();
            cardReports.PerformLayout();
            tblReports.PerformLayout();
            hostReports.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private Panel pnlHomeHeader;
        private FlowLayoutPanel flowHomeHeader;
        private Label lblHomeHeader;
        private Label lblHomeSub;
        private TableLayoutPanel tblStats;
        private CardPanel tileWarnings;
        private Label lblStatWarnings;
        private Label lblStatWarningsCaption;
        private Label lblStatWarningsHint;
        private CardPanel tileRequests;
        private Label lblStatRequests;
        private Label lblStatRequestsCaption;
        private Label lblStatRequestsHint;
        private CardPanel tileBugs;
        private Label lblStatBugs;
        private Label lblStatBugsCaption;
        private Label lblStatBugsHint;
        private CardPanel tileUsers;
        private Label lblStatUsers;
        private Label lblStatUsersCaption;
        private Label lblStatUsersHint;
        private IdentityBlockView identityBlockHome;
        private TableLayoutPanel tblLists;
        private CardPanel cardWarnings;
        private TableLayoutPanel tblWarnings;
        private Label lblWarningsCaption;
        private CardPanel hostWarnings;
        private ListView lvWarnings;
        private CardPanel cardRequests;
        private TableLayoutPanel tblRequests;
        private Label lblRequestsCaption;
        private CardPanel hostRequests;
        private ListView lvRequests;
        private CardPanel cardReports;
        private TableLayoutPanel tblReports;
        private Label lblReportsCaption;
        private CardPanel hostReports;
        private ListView lvBugReports;
        private ColumnHeader colWarningReason;
        private ColumnHeader colWarningSent;
        private ColumnHeader colWarningMessage;
        private ColumnHeader colRequestSubject;
        private ColumnHeader colRequestDue;
        private ColumnHeader colRequestStatus;
        private ColumnHeader colBugDescription;
        private ColumnHeader colBugReported;
        private ColumnHeader colBugStatus;
    }
}
