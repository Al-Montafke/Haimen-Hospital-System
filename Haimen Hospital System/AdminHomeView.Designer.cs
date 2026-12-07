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
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "Out-Of-Date Document", "02 Nov", "Priya Nair" }, -1);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "Wrong data provided", "04 Nov", "Tomas Berg" }, -1);
            ListViewItem listViewItem3 = new ListViewItem(new string[] { "Missing information required", "06 Nov", "Lena Fischer" }, -1);
            ListViewItem listViewItem4 = new ListViewItem(new string[] { "Updated insurance details", "12 Nov", "Pending" }, -1);
            ListViewItem listViewItem5 = new ListViewItem(new string[] { "Proof of address", "15 Nov", "Received" }, -1);
            ListViewItem listViewItem6 = new ListViewItem(new string[] { "Vaccination history", "05 Nov", "Overdue" }, -1);
            ListViewItem listViewItem7 = new ListViewItem(new string[] { "Calendar will not load", "03 Nov", "Open" }, -1);
            ListViewItem listViewItem8 = new ListViewItem(new string[] { "File name shows blank", "05 Nov", "In progress" }, -1);
            ListViewItem listViewItem9 = new ListViewItem(new string[] { "Reset button unresponsive", "07 Nov", "Resolved" }, -1);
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
            colWarningReason = new ColumnHeader();
            colWarningSent = new ColumnHeader();
            colWarningMessage = new ColumnHeader();
            cardRequests = new CardPanel();
            tblRequests = new TableLayoutPanel();
            lblRequestsCaption = new Label();
            hostRequests = new CardPanel();
            lvRequests = new ListView();
            colRequestSubject = new ColumnHeader();
            colRequestDue = new ColumnHeader();
            colRequestStatus = new ColumnHeader();
            cardReports = new CardPanel();
            tblReports = new TableLayoutPanel();
            lblReportsCaption = new Label();
            hostReports = new CardPanel();
            lvBugReports = new ListView();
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
            tblRoot.BackColor = Color.Transparent;
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(pnlHomeHeader, 0, 0);
            tblRoot.Controls.Add(tblStats, 0, 1);
            tblRoot.Controls.Add(identityBlockHome, 0, 2);
            tblRoot.Controls.Add(tblLists, 0, 3);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 4;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.Size = new Size(1324, 808);
            tblRoot.TabIndex = 0;
            // 
            // pnlHomeHeader
            // 
            pnlHomeHeader.BackColor = Color.Transparent;
            pnlHomeHeader.Controls.Add(flowHomeHeader);
            pnlHomeHeader.Dock = DockStyle.Fill;
            pnlHomeHeader.Location = new Point(0, 0);
            pnlHomeHeader.Margin = new Padding(0);
            pnlHomeHeader.Name = "pnlHomeHeader";
            pnlHomeHeader.Size = new Size(1324, 60);
            pnlHomeHeader.TabIndex = 1;
            // 
            // flowHomeHeader
            // 
            flowHomeHeader.BackColor = Color.Transparent;
            flowHomeHeader.Controls.Add(lblHomeHeader);
            flowHomeHeader.Controls.Add(lblHomeSub);
            flowHomeHeader.Dock = DockStyle.Fill;
            flowHomeHeader.FlowDirection = FlowDirection.TopDown;
            flowHomeHeader.Location = new Point(0, 0);
            flowHomeHeader.Margin = new Padding(0);
            flowHomeHeader.Name = "flowHomeHeader";
            flowHomeHeader.Size = new Size(1324, 60);
            flowHomeHeader.TabIndex = 2;
            flowHomeHeader.WrapContents = false;
            // 
            // lblHomeHeader
            // 
            lblHomeHeader.AutoSize = true;
            lblHomeHeader.BackColor = Color.Transparent;
            lblHomeHeader.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblHomeHeader.ForeColor = Color.FromArgb(43, 45, 66);
            lblHomeHeader.Location = new Point(0, 0);
            lblHomeHeader.Margin = new Padding(0, 0, 0, 2);
            lblHomeHeader.Name = "lblHomeHeader";
            lblHomeHeader.Size = new Size(198, 32);
            lblHomeHeader.TabIndex = 3;
            lblHomeHeader.Text = "Admin overview";
            // 
            // lblHomeSub
            // 
            lblHomeSub.AutoSize = true;
            lblHomeSub.BackColor = Color.Transparent;
            lblHomeSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblHomeSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblHomeSub.Location = new Point(2, 34);
            lblHomeSub.Margin = new Padding(2, 0, 0, 0);
            lblHomeSub.Name = "lblHomeSub";
            lblHomeSub.Size = new Size(237, 19);
            lblHomeSub.TabIndex = 4;
            lblHomeSub.Text = "A quick look at what needs attention.";
            // 
            // tblStats
            // 
            tblStats.BackColor = Color.Transparent;
            tblStats.ColumnCount = 4;
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.Controls.Add(tileWarnings, 0, 0);
            tblStats.Controls.Add(tileRequests, 1, 0);
            tblStats.Controls.Add(tileBugs, 2, 0);
            tblStats.Controls.Add(tileUsers, 3, 0);
            tblStats.Dock = DockStyle.Fill;
            tblStats.Location = new Point(0, 68);
            tblStats.Margin = new Padding(0, 8, 0, 0);
            tblStats.Name = "tblStats";
            tblStats.RowCount = 1;
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblStats.Size = new Size(1324, 116);
            tblStats.TabIndex = 5;
            // 
            // tileWarnings
            // 
            tileWarnings.BackColor = Color.Transparent;
            tileWarnings.Controls.Add(lblStatWarnings);
            tileWarnings.Controls.Add(lblStatWarningsCaption);
            tileWarnings.Controls.Add(lblStatWarningsHint);
            tileWarnings.Dock = DockStyle.Fill;
            tileWarnings.Location = new Point(0, 0);
            tileWarnings.Margin = new Padding(0, 0, 4, 0);
            tileWarnings.Name = "tileWarnings";
            tileWarnings.Padding = new Padding(20, 12, 14, 16);
            tileWarnings.Size = new Size(327, 116);
            tileWarnings.TabIndex = 6;
            // 
            // lblStatWarnings
            // 
            lblStatWarnings.BackColor = Color.Transparent;
            lblStatWarnings.Dock = DockStyle.Fill;
            lblStatWarnings.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatWarnings.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatWarnings.Location = new Point(20, 32);
            lblStatWarnings.Name = "lblStatWarnings";
            lblStatWarnings.Size = new Size(293, 48);
            lblStatWarnings.TabIndex = 7;
            lblStatWarnings.Text = "3";
            lblStatWarnings.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatWarningsCaption
            // 
            lblStatWarningsCaption.BackColor = Color.Transparent;
            lblStatWarningsCaption.Dock = DockStyle.Top;
            lblStatWarningsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatWarningsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatWarningsCaption.Location = new Point(20, 12);
            lblStatWarningsCaption.Name = "lblStatWarningsCaption";
            lblStatWarningsCaption.Size = new Size(293, 20);
            lblStatWarningsCaption.TabIndex = 8;
            lblStatWarningsCaption.Text = "WARNINGS SENT";
            lblStatWarningsCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatWarningsHint
            // 
            lblStatWarningsHint.BackColor = Color.Transparent;
            lblStatWarningsHint.Dock = DockStyle.Bottom;
            lblStatWarningsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatWarningsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatWarningsHint.Location = new Point(20, 80);
            lblStatWarningsHint.Name = "lblStatWarningsHint";
            lblStatWarningsHint.Size = new Size(293, 20);
            lblStatWarningsHint.TabIndex = 9;
            lblStatWarningsHint.Text = "Sent to users";
            lblStatWarningsHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tileRequests
            // 
            tileRequests.BackColor = Color.Transparent;
            tileRequests.Controls.Add(lblStatRequests);
            tileRequests.Controls.Add(lblStatRequestsCaption);
            tileRequests.Controls.Add(lblStatRequestsHint);
            tileRequests.Dock = DockStyle.Fill;
            tileRequests.Location = new Point(331, 0);
            tileRequests.Margin = new Padding(0, 0, 4, 0);
            tileRequests.Name = "tileRequests";
            tileRequests.Padding = new Padding(20, 12, 14, 16);
            tileRequests.Size = new Size(327, 116);
            tileRequests.TabIndex = 10;
            // 
            // lblStatRequests
            // 
            lblStatRequests.BackColor = Color.Transparent;
            lblStatRequests.Dock = DockStyle.Fill;
            lblStatRequests.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatRequests.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatRequests.Location = new Point(20, 32);
            lblStatRequests.Name = "lblStatRequests";
            lblStatRequests.Size = new Size(293, 48);
            lblStatRequests.TabIndex = 11;
            lblStatRequests.Text = "3";
            lblStatRequests.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatRequestsCaption
            // 
            lblStatRequestsCaption.BackColor = Color.Transparent;
            lblStatRequestsCaption.Dock = DockStyle.Top;
            lblStatRequestsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatRequestsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRequestsCaption.Location = new Point(20, 12);
            lblStatRequestsCaption.Name = "lblStatRequestsCaption";
            lblStatRequestsCaption.Size = new Size(293, 20);
            lblStatRequestsCaption.TabIndex = 12;
            lblStatRequestsCaption.Text = "INFO REQUESTS";
            lblStatRequestsCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatRequestsHint
            // 
            lblStatRequestsHint.BackColor = Color.Transparent;
            lblStatRequestsHint.Dock = DockStyle.Bottom;
            lblStatRequestsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatRequestsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatRequestsHint.Location = new Point(20, 80);
            lblStatRequestsHint.Name = "lblStatRequestsHint";
            lblStatRequestsHint.Size = new Size(293, 20);
            lblStatRequestsHint.TabIndex = 13;
            lblStatRequestsHint.Text = "Waiting on users";
            lblStatRequestsHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tileBugs
            // 
            tileBugs.BackColor = Color.Transparent;
            tileBugs.Controls.Add(lblStatBugs);
            tileBugs.Controls.Add(lblStatBugsCaption);
            tileBugs.Controls.Add(lblStatBugsHint);
            tileBugs.Dock = DockStyle.Fill;
            tileBugs.Location = new Point(662, 0);
            tileBugs.Margin = new Padding(0, 0, 4, 0);
            tileBugs.Name = "tileBugs";
            tileBugs.Padding = new Padding(20, 12, 14, 16);
            tileBugs.Size = new Size(327, 116);
            tileBugs.TabIndex = 14;
            // 
            // lblStatBugs
            // 
            lblStatBugs.BackColor = Color.Transparent;
            lblStatBugs.Dock = DockStyle.Fill;
            lblStatBugs.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatBugs.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatBugs.Location = new Point(20, 32);
            lblStatBugs.Name = "lblStatBugs";
            lblStatBugs.Size = new Size(293, 48);
            lblStatBugs.TabIndex = 15;
            lblStatBugs.Text = "3";
            lblStatBugs.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatBugsCaption
            // 
            lblStatBugsCaption.BackColor = Color.Transparent;
            lblStatBugsCaption.Dock = DockStyle.Top;
            lblStatBugsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatBugsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatBugsCaption.Location = new Point(20, 12);
            lblStatBugsCaption.Name = "lblStatBugsCaption";
            lblStatBugsCaption.Size = new Size(293, 20);
            lblStatBugsCaption.TabIndex = 16;
            lblStatBugsCaption.Text = "BUG REPORTS";
            lblStatBugsCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatBugsHint
            // 
            lblStatBugsHint.BackColor = Color.Transparent;
            lblStatBugsHint.Dock = DockStyle.Bottom;
            lblStatBugsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatBugsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatBugsHint.Location = new Point(20, 80);
            lblStatBugsHint.Name = "lblStatBugsHint";
            lblStatBugsHint.Size = new Size(293, 20);
            lblStatBugsHint.TabIndex = 17;
            lblStatBugsHint.Text = "From the team";
            lblStatBugsHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tileUsers
            // 
            tileUsers.BackColor = Color.Transparent;
            tileUsers.Controls.Add(lblStatUsers);
            tileUsers.Controls.Add(lblStatUsersCaption);
            tileUsers.Controls.Add(lblStatUsersHint);
            tileUsers.Dock = DockStyle.Fill;
            tileUsers.Location = new Point(993, 0);
            tileUsers.Margin = new Padding(0, 0, 4, 0);
            tileUsers.Name = "tileUsers";
            tileUsers.Padding = new Padding(20, 12, 14, 16);
            tileUsers.Size = new Size(327, 116);
            tileUsers.TabIndex = 18;
            // 
            // lblStatUsers
            // 
            lblStatUsers.BackColor = Color.Transparent;
            lblStatUsers.Dock = DockStyle.Fill;
            lblStatUsers.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatUsers.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatUsers.Location = new Point(20, 32);
            lblStatUsers.Name = "lblStatUsers";
            lblStatUsers.Size = new Size(293, 48);
            lblStatUsers.TabIndex = 19;
            lblStatUsers.Text = "48";
            lblStatUsers.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatUsersCaption
            // 
            lblStatUsersCaption.BackColor = Color.Transparent;
            lblStatUsersCaption.Dock = DockStyle.Top;
            lblStatUsersCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatUsersCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatUsersCaption.Location = new Point(20, 12);
            lblStatUsersCaption.Name = "lblStatUsersCaption";
            lblStatUsersCaption.Size = new Size(293, 20);
            lblStatUsersCaption.TabIndex = 20;
            lblStatUsersCaption.Text = "ACTIVE TODAY";
            lblStatUsersCaption.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatUsersHint
            // 
            lblStatUsersHint.BackColor = Color.Transparent;
            lblStatUsersHint.Dock = DockStyle.Bottom;
            lblStatUsersHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatUsersHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatUsersHint.Location = new Point(20, 80);
            lblStatUsersHint.Name = "lblStatUsersHint";
            lblStatUsersHint.Size = new Size(293, 20);
            lblStatUsersHint.TabIndex = 21;
            lblStatUsersHint.Text = "Signed in this week";
            lblStatUsersHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // identityBlockHome
            // 
            identityBlockHome.Age = "26";
            identityBlockHome.BackColor = Color.Transparent;
            identityBlockHome.Birthday = "14/04/1999";
            identityBlockHome.Dock = DockStyle.Fill;
            identityBlockHome.Email = "example@gmail.com";
            identityBlockHome.Ethnicity = "European";
            identityBlockHome.Font = new Font("Segoe UI Variable Text", 9F);
            identityBlockHome.Gender = "Male";
            identityBlockHome.Initials = "PN";
            identityBlockHome.Location = new Point(0, 192);
            identityBlockHome.Margin = new Padding(0, 8, 0, 0);
            identityBlockHome.Name = "identityBlockHome";
            identityBlockHome.NationalID = "241-21443553423-11212-42";
            identityBlockHome.Size = new Size(1324, 198);
            identityBlockHome.TabIndex = 22;
            identityBlockHome.UserCode = "HMN-20418";
            identityBlockHome.UserId = new Guid("69d62698-1d26-4066-af56-560971340a5b");
            identityBlockHome.UserImage = null;
            identityBlockHome.UserName = "Jacob";
            // 
            // tblLists
            // 
            tblLists.BackColor = Color.Transparent;
            tblLists.ColumnCount = 3;
            tblLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tblLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tblLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tblLists.Controls.Add(cardWarnings, 0, 0);
            tblLists.Controls.Add(cardRequests, 1, 0);
            tblLists.Controls.Add(cardReports, 2, 0);
            tblLists.Dock = DockStyle.Fill;
            tblLists.Location = new Point(0, 394);
            tblLists.Margin = new Padding(0, 4, 0, 0);
            tblLists.Name = "tblLists";
            tblLists.RowCount = 1;
            tblLists.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLists.Size = new Size(1324, 414);
            tblLists.TabIndex = 23;
            // 
            // cardWarnings
            // 
            cardWarnings.BackColor = Color.Transparent;
            cardWarnings.Controls.Add(tblWarnings);
            cardWarnings.Dock = DockStyle.Fill;
            cardWarnings.Location = new Point(0, 0);
            cardWarnings.Margin = new Padding(0, 0, 4, 0);
            cardWarnings.Name = "cardWarnings";
            cardWarnings.Padding = new Padding(18, 14, 18, 18);
            cardWarnings.Size = new Size(472, 414);
            cardWarnings.TabIndex = 24;
            // 
            // tblWarnings
            // 
            tblWarnings.BackColor = Color.Transparent;
            tblWarnings.ColumnCount = 1;
            tblWarnings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblWarnings.Controls.Add(lblWarningsCaption, 0, 0);
            tblWarnings.Controls.Add(hostWarnings, 0, 1);
            tblWarnings.Dock = DockStyle.Fill;
            tblWarnings.Location = new Point(18, 14);
            tblWarnings.Margin = new Padding(0);
            tblWarnings.Name = "tblWarnings";
            tblWarnings.RowCount = 2;
            tblWarnings.RowStyles.Add(new RowStyle());
            tblWarnings.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblWarnings.Size = new Size(436, 382);
            tblWarnings.TabIndex = 25;
            // 
            // lblWarningsCaption
            // 
            lblWarningsCaption.Anchor = AnchorStyles.Left;
            lblWarningsCaption.AutoSize = true;
            lblWarningsCaption.BackColor = Color.Transparent;
            lblWarningsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblWarningsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblWarningsCaption.Location = new Point(0, 0);
            lblWarningsCaption.Margin = new Padding(0, 0, 0, 8);
            lblWarningsCaption.Name = "lblWarningsCaption";
            lblWarningsCaption.Size = new Size(109, 20);
            lblWarningsCaption.TabIndex = 26;
            lblWarningsCaption.Text = "Warnings sent";
            // 
            // hostWarnings
            // 
            hostWarnings.BackColor = Color.Transparent;
            hostWarnings.Controls.Add(lvWarnings);
            hostWarnings.Dock = DockStyle.Fill;
            hostWarnings.Location = new Point(0, 28);
            hostWarnings.Margin = new Padding(0);
            hostWarnings.Name = "hostWarnings";
            hostWarnings.Padding = new Padding(6);
            hostWarnings.Radius = 11;
            hostWarnings.Shadow = false;
            hostWarnings.Size = new Size(436, 354);
            hostWarnings.TabIndex = 27;
            // 
            // lvWarnings
            // 
            lvWarnings.Columns.AddRange(new ColumnHeader[] { colWarningReason, colWarningSent, colWarningMessage });
            lvWarnings.Dock = DockStyle.Fill;
            lvWarnings.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvWarnings.FullRowSelect = true;
            lvWarnings.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvWarnings.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3 });
            lvWarnings.Location = new Point(6, 6);
            lvWarnings.Name = "lvWarnings";
            lvWarnings.Size = new Size(424, 342);
            lvWarnings.TabIndex = 28;
            lvWarnings.UseCompatibleStateImageBehavior = false;
            lvWarnings.View = View.Details;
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
            // cardRequests
            // 
            cardRequests.BackColor = Color.Transparent;
            cardRequests.Controls.Add(tblRequests);
            cardRequests.Dock = DockStyle.Fill;
            cardRequests.Location = new Point(480, 0);
            cardRequests.Margin = new Padding(4, 0, 4, 0);
            cardRequests.Name = "cardRequests";
            cardRequests.Padding = new Padding(18, 14, 18, 18);
            cardRequests.Size = new Size(415, 414);
            cardRequests.TabIndex = 29;
            // 
            // tblRequests
            // 
            tblRequests.BackColor = Color.Transparent;
            tblRequests.ColumnCount = 1;
            tblRequests.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRequests.Controls.Add(lblRequestsCaption, 0, 0);
            tblRequests.Controls.Add(hostRequests, 0, 1);
            tblRequests.Dock = DockStyle.Fill;
            tblRequests.Location = new Point(18, 14);
            tblRequests.Margin = new Padding(0);
            tblRequests.Name = "tblRequests";
            tblRequests.RowCount = 2;
            tblRequests.RowStyles.Add(new RowStyle());
            tblRequests.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRequests.Size = new Size(379, 382);
            tblRequests.TabIndex = 30;
            // 
            // lblRequestsCaption
            // 
            lblRequestsCaption.Anchor = AnchorStyles.Left;
            lblRequestsCaption.AutoSize = true;
            lblRequestsCaption.BackColor = Color.Transparent;
            lblRequestsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblRequestsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblRequestsCaption.Location = new Point(0, 0);
            lblRequestsCaption.Margin = new Padding(0, 0, 0, 8);
            lblRequestsCaption.Name = "lblRequestsCaption";
            lblRequestsCaption.Size = new Size(158, 20);
            lblRequestsCaption.TabIndex = 31;
            lblRequestsCaption.Text = "Information requests";
            // 
            // hostRequests
            // 
            hostRequests.BackColor = Color.Transparent;
            hostRequests.Controls.Add(lvRequests);
            hostRequests.Dock = DockStyle.Fill;
            hostRequests.Location = new Point(0, 28);
            hostRequests.Margin = new Padding(0);
            hostRequests.Name = "hostRequests";
            hostRequests.Padding = new Padding(6);
            hostRequests.Radius = 11;
            hostRequests.Shadow = false;
            hostRequests.Size = new Size(379, 354);
            hostRequests.TabIndex = 32;
            // 
            // lvRequests
            // 
            lvRequests.Columns.AddRange(new ColumnHeader[] { colRequestSubject, colRequestDue, colRequestStatus });
            lvRequests.Dock = DockStyle.Fill;
            lvRequests.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvRequests.FullRowSelect = true;
            lvRequests.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvRequests.Items.AddRange(new ListViewItem[] { listViewItem4, listViewItem5, listViewItem6 });
            lvRequests.Location = new Point(6, 6);
            lvRequests.Name = "lvRequests";
            lvRequests.Size = new Size(367, 342);
            lvRequests.TabIndex = 33;
            lvRequests.UseCompatibleStateImageBehavior = false;
            lvRequests.View = View.Details;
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
            // cardReports
            // 
            cardReports.BackColor = Color.Transparent;
            cardReports.Controls.Add(tblReports);
            cardReports.Dock = DockStyle.Fill;
            cardReports.Location = new Point(903, 0);
            cardReports.Margin = new Padding(4, 0, 0, 0);
            cardReports.Name = "cardReports";
            cardReports.Padding = new Padding(18, 14, 18, 18);
            cardReports.Size = new Size(421, 414);
            cardReports.TabIndex = 34;
            // 
            // tblReports
            // 
            tblReports.BackColor = Color.Transparent;
            tblReports.ColumnCount = 1;
            tblReports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblReports.Controls.Add(lblReportsCaption, 0, 0);
            tblReports.Controls.Add(hostReports, 0, 1);
            tblReports.Dock = DockStyle.Fill;
            tblReports.Location = new Point(18, 14);
            tblReports.Margin = new Padding(0);
            tblReports.Name = "tblReports";
            tblReports.RowCount = 2;
            tblReports.RowStyles.Add(new RowStyle());
            tblReports.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblReports.Size = new Size(385, 382);
            tblReports.TabIndex = 35;
            // 
            // lblReportsCaption
            // 
            lblReportsCaption.Anchor = AnchorStyles.Left;
            lblReportsCaption.AutoSize = true;
            lblReportsCaption.BackColor = Color.Transparent;
            lblReportsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblReportsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblReportsCaption.Location = new Point(0, 0);
            lblReportsCaption.Margin = new Padding(0, 0, 0, 8);
            lblReportsCaption.Name = "lblReportsCaption";
            lblReportsCaption.Size = new Size(91, 20);
            lblReportsCaption.TabIndex = 36;
            lblReportsCaption.Text = "Bug reports";
            // 
            // hostReports
            // 
            hostReports.BackColor = Color.Transparent;
            hostReports.Controls.Add(lvBugReports);
            hostReports.Dock = DockStyle.Fill;
            hostReports.Location = new Point(0, 28);
            hostReports.Margin = new Padding(0);
            hostReports.Name = "hostReports";
            hostReports.Padding = new Padding(6);
            hostReports.Radius = 11;
            hostReports.Shadow = false;
            hostReports.Size = new Size(385, 354);
            hostReports.TabIndex = 37;
            // 
            // lvBugReports
            // 
            lvBugReports.Columns.AddRange(new ColumnHeader[] { colBugDescription, colBugReported, colBugStatus });
            lvBugReports.Dock = DockStyle.Fill;
            lvBugReports.Font = new Font("Segoe UI Variable Text", 10.5F);
            lvBugReports.FullRowSelect = true;
            lvBugReports.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvBugReports.Items.AddRange(new ListViewItem[] { listViewItem7, listViewItem8, listViewItem9 });
            lvBugReports.Location = new Point(6, 6);
            lvBugReports.Name = "lvBugReports";
            lvBugReports.Size = new Size(373, 342);
            lvBugReports.TabIndex = 38;
            lvBugReports.UseCompatibleStateImageBehavior = false;
            lvBugReports.View = View.Details;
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
            Controls.Add(tblRoot);
            Name = "AdminHomeView";
            Size = new Size(1324, 808);
            tblRoot.ResumeLayout(false);
            pnlHomeHeader.ResumeLayout(false);
            flowHomeHeader.ResumeLayout(false);
            flowHomeHeader.PerformLayout();
            tblStats.ResumeLayout(false);
            tileWarnings.ResumeLayout(false);
            tileRequests.ResumeLayout(false);
            tileBugs.ResumeLayout(false);
            tileUsers.ResumeLayout(false);
            tblLists.ResumeLayout(false);
            cardWarnings.ResumeLayout(false);
            tblWarnings.ResumeLayout(false);
            tblWarnings.PerformLayout();
            hostWarnings.ResumeLayout(false);
            cardRequests.ResumeLayout(false);
            tblRequests.ResumeLayout(false);
            tblRequests.PerformLayout();
            hostRequests.ResumeLayout(false);
            cardReports.ResumeLayout(false);
            tblReports.ResumeLayout(false);
            tblReports.PerformLayout();
            hostReports.ResumeLayout(false);
            ResumeLayout(false);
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
