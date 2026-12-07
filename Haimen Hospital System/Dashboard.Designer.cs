namespace Haimen_Hospital_System
{
    partial class Dashboard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlContent = new Panel();
            homeViewPatient = new PatientHomeView();
            pnlTopBar = new Panel();
            lblstats = new Label();
            tblWho = new TableLayoutPanel();
            tblWhoText = new TableLayoutPanel();
            lblSignedAsCaption = new Label();
            flowWhoName = new FlowLayoutPanel();
            lblusr = new Label();
            lblrole = new ChipLabel();
            avatarUser = new Avatar();
            lblDashboardCaption = new Label();
            lblBreadcrumb = new Label();
            pnlTopDivider = new Panel();
            sidebar = new Sidebar();
            btnlogout = new ModernButton();
            navReportBug = new NavItem();
            navSystemHealth = new NavItem();
            navRequestInfoUpdate = new NavItem();
            navSendWarning = new NavItem();
            grpAdmin = new NavItem();
            navPatientsMedRecord = new NavItem();
            navPatientsRegister = new NavItem();
            navPatientsSearch = new NavItem();
            grpPatients = new NavItem();
            navBook = new NavItem();
            grpAppointments = new NavItem();
            navDoctorTimings = new NavItem();
            navMedicalRecord = new NavItem();
            navHome = new NavItem();
            lblHospitalName = new Label();
            logoMark = new LogoMark();
            contextMenuStrip1 = new ContextMenuStrip(components);
            pnlContent.SuspendLayout();
            pnlTopBar.SuspendLayout();
            tblWho.SuspendLayout();
            tblWhoText.SuspendLayout();
            flowWhoName.SuspendLayout();
            sidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(250, 247, 242);
            pnlContent.Controls.Add(homeViewPatient);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(264, 72);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(22, 14, 22, 8);
            pnlContent.Size = new Size(1368, 830);
            pnlContent.TabIndex = 2;
            // 
            // homeViewPatient
            // 
            homeViewPatient.BackColor = Color.FromArgb(250, 247, 242);
            homeViewPatient.Dock = DockStyle.Fill;
            homeViewPatient.Font = new Font("Segoe UI Variable Text", 9F);
            homeViewPatient.Location = new Point(22, 14);
            homeViewPatient.Name = "homeViewPatient";
            homeViewPatient.Size = new Size(1324, 808);
            homeViewPatient.TabIndex = 0;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.FromArgb(250, 247, 242);
            pnlTopBar.Controls.Add(lblstats);
            pnlTopBar.Controls.Add(tblWho);
            pnlTopBar.Controls.Add(lblDashboardCaption);
            pnlTopBar.Controls.Add(lblBreadcrumb);
            pnlTopBar.Controls.Add(pnlTopDivider);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(264, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1368, 72);
            pnlTopBar.TabIndex = 1;
            // 
            // lblstats
            // 
            lblstats.AutoSize = true;
            lblstats.Location = new Point(560, 26);
            lblstats.Name = "lblstats";
            lblstats.Size = new Size(0, 19);
            lblstats.TabIndex = 4;
            lblstats.Visible = false;
            // 
            // tblWho
            // 
            tblWho.AutoSize = true;
            tblWho.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblWho.BackColor = Color.Transparent;
            tblWho.ColumnCount = 3;
            tblWho.ColumnStyles.Add(new ColumnStyle());
            tblWho.ColumnStyles.Add(new ColumnStyle());
            tblWho.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            tblWho.Controls.Add(tblWhoText, 0, 0);
            tblWho.Controls.Add(avatarUser, 1, 0);
            tblWho.Dock = DockStyle.Right;
            tblWho.Location = new Point(1130, 0);
            tblWho.Margin = new Padding(0);
            tblWho.Name = "tblWho";
            tblWho.RowCount = 1;
            tblWho.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblWho.Size = new Size(238, 71);
            tblWho.TabIndex = 2;
            // 
            // tblWhoText
            // 
            tblWhoText.Anchor = AnchorStyles.None;
            tblWhoText.AutoSize = true;
            tblWhoText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblWhoText.ColumnCount = 1;
            tblWhoText.ColumnStyles.Add(new ColumnStyle());
            tblWhoText.Controls.Add(lblSignedAsCaption, 0, 0);
            tblWhoText.Controls.Add(flowWhoName, 0, 1);
            tblWhoText.Location = new Point(0, 15);
            tblWhoText.Margin = new Padding(0, 0, 12, 0);
            tblWhoText.Name = "tblWhoText";
            tblWhoText.RowCount = 2;
            tblWhoText.RowStyles.Add(new RowStyle());
            tblWhoText.RowStyles.Add(new RowStyle());
            tblWhoText.Size = new Size(158, 41);
            tblWhoText.TabIndex = 0;
            // 
            // lblSignedAsCaption
            // 
            lblSignedAsCaption.Anchor = AnchorStyles.Right;
            lblSignedAsCaption.AutoSize = true;
            lblSignedAsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblSignedAsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblSignedAsCaption.Location = new Point(79, 0);
            lblSignedAsCaption.Margin = new Padding(0, 0, 0, 2);
            lblSignedAsCaption.Name = "lblSignedAsCaption";
            lblSignedAsCaption.Size = new Size(79, 15);
            lblSignedAsCaption.TabIndex = 0;
            lblSignedAsCaption.Text = "SIGNED IN AS";
            // 
            // flowWhoName
            // 
            flowWhoName.Anchor = AnchorStyles.Right;
            flowWhoName.AutoSize = true;
            flowWhoName.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowWhoName.Controls.Add(lblusr);
            flowWhoName.Controls.Add(lblrole);
            flowWhoName.Location = new Point(0, 17);
            flowWhoName.Margin = new Padding(0);
            flowWhoName.Name = "flowWhoName";
            flowWhoName.Size = new Size(158, 24);
            flowWhoName.TabIndex = 1;
            flowWhoName.WrapContents = false;
            // 
            // lblusr
            // 
            lblusr.Anchor = AnchorStyles.Left;
            lblusr.AutoSize = true;
            lblusr.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lblusr.ForeColor = Color.FromArgb(43, 45, 66);
            lblusr.Location = new Point(0, 2);
            lblusr.Margin = new Padding(0, 0, 8, 0);
            lblusr.Name = "lblusr";
            lblusr.Size = new Size(77, 19);
            lblusr.TabIndex = 0;
            lblusr.Text = "Priya Nair";
            // 
            // lblrole
            // 
            lblrole.Anchor = AnchorStyles.Left;
            lblrole.AutoSize = true;
            lblrole.BackColor = Color.Transparent;
            lblrole.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblrole.Location = new Point(85, 0);
            lblrole.Margin = new Padding(0);
            lblrole.Name = "lblrole";
            lblrole.Size = new Size(73, 24);
            lblrole.TabIndex = 1;
            lblrole.Text = "Patient";
            lblrole.Tone = ChipTone.Coral;
            // 
            // avatarUser
            // 
            avatarUser.Anchor = AnchorStyles.None;
            avatarUser.BackColor = Color.Transparent;
            avatarUser.Location = new Point(170, 15);
            avatarUser.Margin = new Padding(0);
            avatarUser.Name = "avatarUser";
            avatarUser.Size = new Size(40, 40);
            avatarUser.TabIndex = 1;
            avatarUser.TabStop = false;
            // 
            // lblDashboardCaption
            // 
            lblDashboardCaption.AutoSize = true;
            lblDashboardCaption.Font = new Font("Segoe UI Variable Display", 15.75F, FontStyle.Bold);
            lblDashboardCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblDashboardCaption.Location = new Point(28, 29);
            lblDashboardCaption.Name = "lblDashboardCaption";
            lblDashboardCaption.Size = new Size(118, 28);
            lblDashboardCaption.TabIndex = 1;
            lblDashboardCaption.Text = "Dashboard";
            // 
            // lblBreadcrumb
            // 
            lblBreadcrumb.AutoSize = true;
            lblBreadcrumb.Font = new Font("Segoe UI Variable Text", 9F);
            lblBreadcrumb.ForeColor = Color.FromArgb(102, 106, 126);
            lblBreadcrumb.Location = new Point(30, 12);
            lblBreadcrumb.Name = "lblBreadcrumb";
            lblBreadcrumb.Size = new Size(107, 16);
            lblBreadcrumb.TabIndex = 0;
            lblBreadcrumb.Text = "Dashboard / Home";
            // 
            // pnlTopDivider
            // 
            pnlTopDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlTopDivider.Dock = DockStyle.Bottom;
            pnlTopDivider.Location = new Point(0, 71);
            pnlTopDivider.Name = "pnlTopDivider";
            pnlTopDivider.Size = new Size(1368, 1);
            pnlTopDivider.TabIndex = 3;
            // 
            // sidebar
            // 
            sidebar.BackColor = Color.White;
            sidebar.Controls.Add(btnlogout);
            sidebar.Controls.Add(navReportBug);
            sidebar.Controls.Add(navSystemHealth);
            sidebar.Controls.Add(navRequestInfoUpdate);
            sidebar.Controls.Add(navSendWarning);
            sidebar.Controls.Add(grpAdmin);
            sidebar.Controls.Add(navPatientsMedRecord);
            sidebar.Controls.Add(navPatientsRegister);
            sidebar.Controls.Add(navPatientsSearch);
            sidebar.Controls.Add(grpPatients);
            sidebar.Controls.Add(navBook);
            sidebar.Controls.Add(grpAppointments);
            sidebar.Controls.Add(navDoctorTimings);
            sidebar.Controls.Add(navMedicalRecord);
            sidebar.Controls.Add(navHome);
            sidebar.Controls.Add(lblHospitalName);
            sidebar.Controls.Add(logoMark);
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(264, 902);
            sidebar.TabIndex = 0;
            // 
            // btnlogout
            // 
            btnlogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnlogout.FlatStyle = FlatStyle.Flat;
            btnlogout.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnlogout.Location = new Point(14, 840);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(236, 44);
            btnlogout.TabIndex = 14;
            btnlogout.Text = "Logout";
            btnlogout.Variant = ButtonVariant.Danger;
            // 
            // navReportBug
            // 
            navReportBug.BackColor = Color.Transparent;
            navReportBug.Font = new Font("Segoe UI Variable Text", 10.5F);
            navReportBug.Location = new Point(14, 640);
            navReportBug.Name = "navReportBug";
            navReportBug.Size = new Size(236, 42);
            navReportBug.TabIndex = 13;
            navReportBug.Text = "Report Bug";
            //
            // navSystemHealth
            //
            navSystemHealth.BackColor = Color.Transparent;
            navSystemHealth.Font = new Font("Segoe UI Variable Text", 10.5F);
            navSystemHealth.Indent = 1;
            navSystemHealth.Location = new Point(14, 588);
            navSystemHealth.Name = "navSystemHealth";
            navSystemHealth.Size = new Size(236, 42);
            navSystemHealth.TabIndex = 16;
            navSystemHealth.Text = "System Health";
            //
            // navRequestInfoUpdate
            // 
            navRequestInfoUpdate.BackColor = Color.Transparent;
            navRequestInfoUpdate.Font = new Font("Segoe UI Variable Text", 10.5F);
            navRequestInfoUpdate.Indent = 1;
            navRequestInfoUpdate.Location = new Point(14, 544);
            navRequestInfoUpdate.Name = "navRequestInfoUpdate";
            navRequestInfoUpdate.Size = new Size(236, 42);
            navRequestInfoUpdate.TabIndex = 12;
            navRequestInfoUpdate.Text = "Request Information Update";
            // 
            // navSendWarning
            // 
            navSendWarning.BackColor = Color.Transparent;
            navSendWarning.Font = new Font("Segoe UI Variable Text", 10.5F);
            navSendWarning.Indent = 1;
            navSendWarning.Location = new Point(14, 500);
            navSendWarning.Name = "navSendWarning";
            navSendWarning.Size = new Size(236, 42);
            navSendWarning.TabIndex = 11;
            navSendWarning.Text = "Send Warning";
            // 
            // grpAdmin
            // 
            grpAdmin.BackColor = Color.Transparent;
            grpAdmin.Font = new Font("Segoe UI Variable Text", 10.5F);
            grpAdmin.IsGroupLabel = true;
            grpAdmin.Location = new Point(14, 462);
            grpAdmin.Name = "grpAdmin";
            grpAdmin.Size = new Size(236, 36);
            grpAdmin.TabIndex = 10;
            grpAdmin.TabStop = false;
            grpAdmin.Text = "Admin";
            // 
            // navPatientsMedRecord
            // 
            navPatientsMedRecord.BackColor = Color.Transparent;
            navPatientsMedRecord.Font = new Font("Segoe UI Variable Text", 10.5F);
            navPatientsMedRecord.Indent = 1;
            navPatientsMedRecord.Location = new Point(14, 418);
            navPatientsMedRecord.Name = "navPatientsMedRecord";
            navPatientsMedRecord.Size = new Size(236, 42);
            navPatientsMedRecord.TabIndex = 9;
            navPatientsMedRecord.Text = "Medical Record";
            // 
            // navPatientsRegister
            // 
            navPatientsRegister.BackColor = Color.Transparent;
            navPatientsRegister.Font = new Font("Segoe UI Variable Text", 10.5F);
            navPatientsRegister.Indent = 1;
            navPatientsRegister.Location = new Point(14, 374);
            navPatientsRegister.Name = "navPatientsRegister";
            navPatientsRegister.Size = new Size(236, 42);
            navPatientsRegister.TabIndex = 8;
            navPatientsRegister.Text = "Register";
            // 
            // navPatientsSearch
            // 
            navPatientsSearch.BackColor = Color.Transparent;
            navPatientsSearch.Font = new Font("Segoe UI Variable Text", 10.5F);
            navPatientsSearch.Indent = 1;
            navPatientsSearch.Location = new Point(14, 330);
            navPatientsSearch.Name = "navPatientsSearch";
            navPatientsSearch.Size = new Size(236, 42);
            navPatientsSearch.TabIndex = 7;
            navPatientsSearch.Text = "Search";
            // 
            // grpPatients
            // 
            grpPatients.BackColor = Color.Transparent;
            grpPatients.Font = new Font("Segoe UI Variable Text", 10.5F);
            grpPatients.IsGroupLabel = true;
            grpPatients.Location = new Point(14, 292);
            grpPatients.Name = "grpPatients";
            grpPatients.Size = new Size(236, 36);
            grpPatients.TabIndex = 6;
            grpPatients.TabStop = false;
            grpPatients.Text = "Patients";
            // 
            // navBook
            // 
            navBook.BackColor = Color.Transparent;
            navBook.Font = new Font("Segoe UI Variable Text", 10.5F);
            navBook.Indent = 1;
            navBook.Location = new Point(14, 248);
            navBook.Name = "navBook";
            navBook.Size = new Size(236, 42);
            navBook.TabIndex = 5;
            navBook.Text = "Book";
            // 
            // grpAppointments
            // 
            grpAppointments.BackColor = Color.Transparent;
            grpAppointments.Font = new Font("Segoe UI Variable Text", 10.5F);
            grpAppointments.IsGroupLabel = true;
            grpAppointments.Location = new Point(14, 210);
            grpAppointments.Name = "grpAppointments";
            grpAppointments.Size = new Size(236, 36);
            grpAppointments.TabIndex = 4;
            grpAppointments.TabStop = false;
            grpAppointments.Text = "Appointments";
            // 
            // navDoctorTimings
            // 
            navDoctorTimings.BackColor = Color.Transparent;
            navDoctorTimings.Font = new Font("Segoe UI Variable Text", 10.5F);
            navDoctorTimings.Location = new Point(14, 166);
            navDoctorTimings.Name = "navDoctorTimings";
            navDoctorTimings.Size = new Size(236, 42);
            navDoctorTimings.TabIndex = 3;
            navDoctorTimings.Text = "Doctor Timings";
            // 
            // navMedicalRecord
            // 
            navMedicalRecord.BackColor = Color.Transparent;
            navMedicalRecord.Font = new Font("Segoe UI Variable Text", 10.5F);
            navMedicalRecord.Location = new Point(14, 122);
            navMedicalRecord.Name = "navMedicalRecord";
            navMedicalRecord.Size = new Size(236, 42);
            navMedicalRecord.TabIndex = 2;
            navMedicalRecord.Text = "Medical Record";
            // 
            // navHome
            // 
            navHome.BackColor = Color.Transparent;
            navHome.Font = new Font("Segoe UI Variable Text", 10.5F);
            navHome.Location = new Point(14, 78);
            navHome.Name = "navHome";
            navHome.Size = new Size(236, 42);
            navHome.TabIndex = 1;
            navHome.Text = "Home";
            // 
            // lblHospitalName
            // 
            lblHospitalName.BackColor = Color.Transparent;
            lblHospitalName.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold);
            lblHospitalName.ForeColor = Color.FromArgb(43, 45, 66);
            lblHospitalName.Location = new Point(58, 24);
            lblHospitalName.Name = "lblHospitalName";
            lblHospitalName.Size = new Size(180, 28);
            lblHospitalName.TabIndex = 0;
            lblHospitalName.Text = "Haimen Hospital";
            lblHospitalName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // logoMark
            // 
            logoMark.BackColor = Color.Transparent;
            logoMark.Location = new Point(18, 20);
            logoMark.Name = "logoMark";
            logoMark.OnDark = false;
            logoMark.Size = new Size(34, 34);
            logoMark.TabIndex = 15;
            logoMark.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(1632, 902);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(sidebar);
            Font = new Font("Segoe UI Variable Text", 10.5F);
            MinimumSize = new Size(1100, 700);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Haimen Hospital - Dashboard";
            pnlContent.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            tblWho.ResumeLayout(false);
            tblWho.PerformLayout();
            tblWhoText.ResumeLayout(false);
            tblWhoText.PerformLayout();
            flowWhoName.ResumeLayout(false);
            flowWhoName.PerformLayout();
            sidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContent;
        private PatientHomeView homeViewPatient;
        private Panel pnlTopBar;
        private Label lblstats;
        private Panel pnlTopDivider;
        private TableLayoutPanel tblWho;
        private TableLayoutPanel tblWhoText;
        private Label lblSignedAsCaption;
        private FlowLayoutPanel flowWhoName;
        private Label lblusr;
        private ChipLabel lblrole;
        private Avatar avatarUser;
        private Label lblDashboardCaption;
        private Label lblBreadcrumb;
        private Sidebar sidebar;
        private ModernButton btnlogout;
        private NavItem navReportBug;
        private NavItem navRequestInfoUpdate;
        private NavItem navSystemHealth;
        private NavItem navSendWarning;
        private NavItem grpAdmin;
        private NavItem navPatientsMedRecord;
        private NavItem navPatientsRegister;
        private NavItem navPatientsSearch;
        private NavItem grpPatients;
        private NavItem navBook;
        private NavItem grpAppointments;
        private NavItem navDoctorTimings;
        private NavItem navMedicalRecord;
        private NavItem navHome;
        private Label lblHospitalName;
        private LogoMark logoMark;
        private ContextMenuStrip contextMenuStrip1;
    }
}
