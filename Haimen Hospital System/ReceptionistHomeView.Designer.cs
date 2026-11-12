namespace Haimen_Hospital_System
{
    partial class ReceptionistHomeView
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
            tblRoot = new TableLayoutPanel();
            pnlHomeHeader = new Panel();
            flowHomeHeader = new FlowLayoutPanel();
            lblHomeHeader = new Label();
            lblHomeSub = new Label();
            tblStats = new TableLayoutPanel();
            tileToday = new CardPanel();
            lblStatToday = new Label();
            lblStatTodayCaption = new Label();
            lblStatTodayHint = new Label();
            tileOnDuty = new CardPanel();
            lblStatOnDuty = new Label();
            lblStatOnDutyCaption = new Label();
            lblStatOnDutyHint = new Label();
            tileCheckedIn = new CardPanel();
            lblStatCheckedIn = new Label();
            lblStatCheckedInCaption = new Label();
            lblStatCheckedInHint = new Label();
            tileWalkIns = new CardPanel();
            lblStatWalkIns = new Label();
            lblStatWalkInsCaption = new Label();
            lblStatWalkInsHint = new Label();
            identityBlockHome = new IdentityBlockView();
            tblSections = new TableLayoutPanel();
            pnlApptSection = new TableLayoutPanel();
            lblAppointmentsCaption = new Label();
            flowAppointments = new FlowLayoutPanel();
            appointmentCardSample1 = new AppointmentCardView();
            appointmentCardSample2 = new AppointmentCardView();
            pnlDoctorsSection = new TableLayoutPanel();
            lblOnDutyCaption = new Label();
            flowDoctors = new FlowLayoutPanel();
            doctorCardSample1 = new DoctorCardView();
            doctorCardSample2 = new DoctorCardView();
            doctorCardSample3 = new DoctorCardView();
            tblRoot.SuspendLayout();
            pnlHomeHeader.SuspendLayout();
            flowHomeHeader.SuspendLayout();
            tblStats.SuspendLayout();
            tileToday.SuspendLayout();
            tileOnDuty.SuspendLayout();
            tileCheckedIn.SuspendLayout();
            tileWalkIns.SuspendLayout();
            tblSections.SuspendLayout();
            pnlApptSection.SuspendLayout();
            flowAppointments.SuspendLayout();
            pnlDoctorsSection.SuspendLayout();
            flowDoctors.SuspendLayout();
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
            tblRoot.Controls.Add(tblSections, 0, 3);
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
            lblHomeHeader.Text = "Reception overview";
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
            lblHomeSub.Text = "Who is in and what is booked.";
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
            tblStats.Controls.Add(tileToday, 0, 0);
            tblStats.Controls.Add(tileOnDuty, 1, 0);
            tblStats.Controls.Add(tileCheckedIn, 2, 0);
            tblStats.Controls.Add(tileWalkIns, 3, 0);
            tblStats.Name = "tblStats";
            tblStats.TabIndex = 5;
            //
            // tileToday
            //
            tileToday.Dock = DockStyle.Fill;
            tileToday.BackColor = Color.Transparent;
            tileToday.Margin = new Padding(0, 0, 4, 0);
            tileToday.Padding = new Padding(20, 12, 14, 16);
            tileToday.Controls.Add(lblStatToday);
            tileToday.Controls.Add(lblStatTodayCaption);
            tileToday.Controls.Add(lblStatTodayHint);
            tileToday.Name = "tileToday";
            tileToday.TabIndex = 6;
            //
            // lblStatToday
            //
            lblStatToday.BackColor = Color.Transparent;
            lblStatToday.Dock = DockStyle.Fill;
            lblStatToday.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatToday.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatToday.Text = "2";
            lblStatToday.TextAlign = ContentAlignment.MiddleLeft;
            lblStatToday.Name = "lblStatToday";
            lblStatToday.TabIndex = 7;
            //
            // lblStatTodayCaption
            //
            lblStatTodayCaption.Dock = DockStyle.Top;
            lblStatTodayCaption.BackColor = Color.Transparent;
            lblStatTodayCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatTodayCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatTodayCaption.Size = new Size(100, 20);
            lblStatTodayCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatTodayCaption.Text = "TODAY'S APPOINTMENTS";
            lblStatTodayCaption.Name = "lblStatTodayCaption";
            lblStatTodayCaption.TabIndex = 8;
            //
            // lblStatTodayHint
            //
            lblStatTodayHint.Dock = DockStyle.Bottom;
            lblStatTodayHint.BackColor = Color.Transparent;
            lblStatTodayHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatTodayHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatTodayHint.Size = new Size(100, 20);
            lblStatTodayHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatTodayHint.Text = "On the schedule";
            lblStatTodayHint.Name = "lblStatTodayHint";
            lblStatTodayHint.TabIndex = 9;
            //
            // tileOnDuty
            //
            tileOnDuty.Dock = DockStyle.Fill;
            tileOnDuty.BackColor = Color.Transparent;
            tileOnDuty.Margin = new Padding(0, 0, 4, 0);
            tileOnDuty.Padding = new Padding(20, 12, 14, 16);
            tileOnDuty.Controls.Add(lblStatOnDuty);
            tileOnDuty.Controls.Add(lblStatOnDutyCaption);
            tileOnDuty.Controls.Add(lblStatOnDutyHint);
            tileOnDuty.Name = "tileOnDuty";
            tileOnDuty.TabIndex = 10;
            //
            // lblStatOnDuty
            //
            lblStatOnDuty.BackColor = Color.Transparent;
            lblStatOnDuty.Dock = DockStyle.Fill;
            lblStatOnDuty.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatOnDuty.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatOnDuty.Text = "3";
            lblStatOnDuty.TextAlign = ContentAlignment.MiddleLeft;
            lblStatOnDuty.Name = "lblStatOnDuty";
            lblStatOnDuty.TabIndex = 11;
            //
            // lblStatOnDutyCaption
            //
            lblStatOnDutyCaption.Dock = DockStyle.Top;
            lblStatOnDutyCaption.BackColor = Color.Transparent;
            lblStatOnDutyCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatOnDutyCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatOnDutyCaption.Size = new Size(100, 20);
            lblStatOnDutyCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatOnDutyCaption.Text = "DOCTORS ON DUTY";
            lblStatOnDutyCaption.Name = "lblStatOnDutyCaption";
            lblStatOnDutyCaption.TabIndex = 12;
            //
            // lblStatOnDutyHint
            //
            lblStatOnDutyHint.Dock = DockStyle.Bottom;
            lblStatOnDutyHint.BackColor = Color.Transparent;
            lblStatOnDutyHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatOnDutyHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatOnDutyHint.Size = new Size(100, 20);
            lblStatOnDutyHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatOnDutyHint.Text = "In the building";
            lblStatOnDutyHint.Name = "lblStatOnDutyHint";
            lblStatOnDutyHint.TabIndex = 13;
            //
            // tileCheckedIn
            //
            tileCheckedIn.Dock = DockStyle.Fill;
            tileCheckedIn.BackColor = Color.Transparent;
            tileCheckedIn.Margin = new Padding(0, 0, 4, 0);
            tileCheckedIn.Padding = new Padding(20, 12, 14, 16);
            tileCheckedIn.Controls.Add(lblStatCheckedIn);
            tileCheckedIn.Controls.Add(lblStatCheckedInCaption);
            tileCheckedIn.Controls.Add(lblStatCheckedInHint);
            tileCheckedIn.Name = "tileCheckedIn";
            tileCheckedIn.TabIndex = 14;
            //
            // lblStatCheckedIn
            //
            lblStatCheckedIn.BackColor = Color.Transparent;
            lblStatCheckedIn.Dock = DockStyle.Fill;
            lblStatCheckedIn.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatCheckedIn.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatCheckedIn.Text = "5";
            lblStatCheckedIn.TextAlign = ContentAlignment.MiddleLeft;
            lblStatCheckedIn.Name = "lblStatCheckedIn";
            lblStatCheckedIn.TabIndex = 15;
            //
            // lblStatCheckedInCaption
            //
            lblStatCheckedInCaption.Dock = DockStyle.Top;
            lblStatCheckedInCaption.BackColor = Color.Transparent;
            lblStatCheckedInCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatCheckedInCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatCheckedInCaption.Size = new Size(100, 20);
            lblStatCheckedInCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatCheckedInCaption.Text = "CHECKED IN";
            lblStatCheckedInCaption.Name = "lblStatCheckedInCaption";
            lblStatCheckedInCaption.TabIndex = 16;
            //
            // lblStatCheckedInHint
            //
            lblStatCheckedInHint.Dock = DockStyle.Bottom;
            lblStatCheckedInHint.BackColor = Color.Transparent;
            lblStatCheckedInHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatCheckedInHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatCheckedInHint.Size = new Size(100, 20);
            lblStatCheckedInHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatCheckedInHint.Text = "Waiting now";
            lblStatCheckedInHint.Name = "lblStatCheckedInHint";
            lblStatCheckedInHint.TabIndex = 17;
            //
            // tileWalkIns
            //
            tileWalkIns.Dock = DockStyle.Fill;
            tileWalkIns.BackColor = Color.Transparent;
            tileWalkIns.Margin = new Padding(0, 0, 4, 0);
            tileWalkIns.Padding = new Padding(20, 12, 14, 16);
            tileWalkIns.Controls.Add(lblStatWalkIns);
            tileWalkIns.Controls.Add(lblStatWalkInsCaption);
            tileWalkIns.Controls.Add(lblStatWalkInsHint);
            tileWalkIns.Name = "tileWalkIns";
            tileWalkIns.TabIndex = 18;
            //
            // lblStatWalkIns
            //
            lblStatWalkIns.BackColor = Color.Transparent;
            lblStatWalkIns.Dock = DockStyle.Fill;
            lblStatWalkIns.Font = new Font("Segoe UI Variable Display", 24F, FontStyle.Bold);
            lblStatWalkIns.ForeColor = Color.FromArgb(43, 45, 66);
            lblStatWalkIns.Text = "2";
            lblStatWalkIns.TextAlign = ContentAlignment.MiddleLeft;
            lblStatWalkIns.Name = "lblStatWalkIns";
            lblStatWalkIns.TabIndex = 19;
            //
            // lblStatWalkInsCaption
            //
            lblStatWalkInsCaption.Dock = DockStyle.Top;
            lblStatWalkInsCaption.BackColor = Color.Transparent;
            lblStatWalkInsCaption.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblStatWalkInsCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatWalkInsCaption.Size = new Size(100, 20);
            lblStatWalkInsCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblStatWalkInsCaption.Text = "WALK-INS";
            lblStatWalkInsCaption.Name = "lblStatWalkInsCaption";
            lblStatWalkInsCaption.TabIndex = 20;
            //
            // lblStatWalkInsHint
            //
            lblStatWalkInsHint.Dock = DockStyle.Bottom;
            lblStatWalkInsHint.BackColor = Color.Transparent;
            lblStatWalkInsHint.Font = new Font("Segoe UI Variable Text", 9F);
            lblStatWalkInsHint.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatWalkInsHint.Size = new Size(100, 20);
            lblStatWalkInsHint.TextAlign = ContentAlignment.MiddleLeft;
            lblStatWalkInsHint.Text = "Since 08:00";
            lblStatWalkInsHint.Name = "lblStatWalkInsHint";
            lblStatWalkInsHint.TabIndex = 21;
            //
            // identityBlockHome
            //
            identityBlockHome.Dock = DockStyle.Fill;
            identityBlockHome.Margin = new Padding(0, 8, 0, 0);
            identityBlockHome.Size = new Size(980, 190);
            identityBlockHome.Name = "identityBlockHome";
            identityBlockHome.TabIndex = 22;
            //
            // tblSections
            //
            tblSections.Dock = DockStyle.Fill;
            tblSections.BackColor = Color.Transparent;
            tblSections.Margin = new Padding(0, 4, 0, 0);
            tblSections.ColumnCount = 2;
            tblSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSections.RowCount = 1;
            tblSections.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSections.Controls.Add(pnlApptSection, 0, 0);
            tblSections.Controls.Add(pnlDoctorsSection, 1, 0);
            tblSections.Name = "tblSections";
            tblSections.TabIndex = 23;
            //
            // pnlApptSection
            //
            pnlApptSection.Dock = DockStyle.Fill;
            pnlApptSection.BackColor = Color.Transparent;
            pnlApptSection.Margin = new Padding(0, 0, 8, 0);
            pnlApptSection.ColumnCount = 1;
            pnlApptSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlApptSection.RowCount = 2;
            pnlApptSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pnlApptSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlApptSection.Controls.Add(lblAppointmentsCaption, 0, 0);
            pnlApptSection.Controls.Add(flowAppointments, 0, 1);
            pnlApptSection.Name = "pnlApptSection";
            pnlApptSection.TabIndex = 24;
            //
            // lblAppointmentsCaption
            //
            lblAppointmentsCaption.Anchor = AnchorStyles.Left;
            lblAppointmentsCaption.AutoSize = true;
            lblAppointmentsCaption.BackColor = Color.Transparent;
            lblAppointmentsCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblAppointmentsCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblAppointmentsCaption.Margin = new Padding(2, 0, 0, 8);
            lblAppointmentsCaption.Text = "Today's appointments";
            lblAppointmentsCaption.Name = "lblAppointmentsCaption";
            lblAppointmentsCaption.TabIndex = 25;
            //
            // flowAppointments
            //
            flowAppointments.Dock = DockStyle.Fill;
            flowAppointments.BackColor = Color.Transparent;
            flowAppointments.AutoScroll = true;
            flowAppointments.FlowDirection = FlowDirection.TopDown;
            flowAppointments.Margin = new Padding(0, 0, 0, 0);
            flowAppointments.WrapContents = false;
            flowAppointments.Controls.Add(appointmentCardSample1);
            flowAppointments.Controls.Add(appointmentCardSample2);
            flowAppointments.Name = "flowAppointments";
            flowAppointments.TabIndex = 26;
            //
            // appointmentCardSample1
            //
            appointmentCardSample1.Margin = new Padding(0, 0, 0, 4);
            appointmentCardSample1.Size = new Size(470, 180);
            appointmentCardSample1.Name = "appointmentCardSample1";
            appointmentCardSample1.TabIndex = 27;
            //
            // appointmentCardSample2
            //
            appointmentCardSample2.Margin = new Padding(0, 0, 0, 4);
            appointmentCardSample2.Size = new Size(470, 180);
            appointmentCardSample2.Name = "appointmentCardSample2";
            appointmentCardSample2.TabIndex = 28;
            //
            // pnlDoctorsSection
            //
            pnlDoctorsSection.Dock = DockStyle.Fill;
            pnlDoctorsSection.BackColor = Color.Transparent;
            pnlDoctorsSection.Margin = new Padding(8, 0, 0, 0);
            pnlDoctorsSection.ColumnCount = 1;
            pnlDoctorsSection.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlDoctorsSection.RowCount = 2;
            pnlDoctorsSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pnlDoctorsSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlDoctorsSection.Controls.Add(lblOnDutyCaption, 0, 0);
            pnlDoctorsSection.Controls.Add(flowDoctors, 0, 1);
            pnlDoctorsSection.Name = "pnlDoctorsSection";
            pnlDoctorsSection.TabIndex = 29;
            //
            // lblOnDutyCaption
            //
            lblOnDutyCaption.Anchor = AnchorStyles.Left;
            lblOnDutyCaption.AutoSize = true;
            lblOnDutyCaption.BackColor = Color.Transparent;
            lblOnDutyCaption.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblOnDutyCaption.ForeColor = Color.FromArgb(43, 45, 66);
            lblOnDutyCaption.Margin = new Padding(2, 0, 0, 8);
            lblOnDutyCaption.Text = "Doctors on duty";
            lblOnDutyCaption.Name = "lblOnDutyCaption";
            lblOnDutyCaption.TabIndex = 30;
            //
            // flowDoctors
            //
            flowDoctors.Dock = DockStyle.Fill;
            flowDoctors.BackColor = Color.Transparent;
            flowDoctors.AutoScroll = true;
            flowDoctors.FlowDirection = FlowDirection.TopDown;
            flowDoctors.Margin = new Padding(0, 0, 0, 0);
            flowDoctors.WrapContents = false;
            flowDoctors.Controls.Add(doctorCardSample1);
            flowDoctors.Controls.Add(doctorCardSample2);
            flowDoctors.Controls.Add(doctorCardSample3);
            flowDoctors.Name = "flowDoctors";
            flowDoctors.TabIndex = 31;
            //
            // doctorCardSample1
            //
            doctorCardSample1.DoctorImage = Properties.Resources.Drake_Remoray;
            doctorCardSample1.DoctorName = "Drake Remoray";
            doctorCardSample1.DoctorProfession = "Surgeon";
            doctorCardSample1.DoctorRoom = "R301";
            doctorCardSample1.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample1.Size = new Size(440, 104);
            doctorCardSample1.Name = "doctorCardSample1";
            doctorCardSample1.TabIndex = 32;
            //
            // doctorCardSample2
            //
            doctorCardSample2.DoctorImage = Properties.Resources.Elena_Rostova;
            doctorCardSample2.DoctorName = "Elena Rostova";
            doctorCardSample2.DoctorProfession = "Cardiologist";
            doctorCardSample2.DoctorRoom = "R302";
            doctorCardSample2.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample2.Size = new Size(440, 104);
            doctorCardSample2.Name = "doctorCardSample2";
            doctorCardSample2.TabIndex = 33;
            //
            // doctorCardSample3
            //
            doctorCardSample3.DoctorImage = Properties.Resources.Marcus_Vence;
            doctorCardSample3.DoctorName = "Marcus Vance";
            doctorCardSample3.DoctorProfession = "Neurologist";
            doctorCardSample3.DoctorRoom = "R415";
            doctorCardSample3.Margin = new Padding(0, 0, 0, 4);
            doctorCardSample3.Size = new Size(440, 104);
            doctorCardSample3.Name = "doctorCardSample3";
            doctorCardSample3.TabIndex = 34;
            //
            // ReceptionistHomeView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Size = new Size(1324, 808);
            Controls.Add(tblRoot);
            Name = "ReceptionistHomeView";
            tblRoot.ResumeLayout(false);
            pnlHomeHeader.ResumeLayout(false);
            flowHomeHeader.ResumeLayout(false);
            tblStats.ResumeLayout(false);
            tileToday.ResumeLayout(false);
            tileOnDuty.ResumeLayout(false);
            tileCheckedIn.ResumeLayout(false);
            tileWalkIns.ResumeLayout(false);
            tblSections.ResumeLayout(false);
            pnlApptSection.ResumeLayout(false);
            flowAppointments.ResumeLayout(false);
            pnlDoctorsSection.ResumeLayout(false);
            flowDoctors.ResumeLayout(false);
            tblRoot.PerformLayout();
            pnlHomeHeader.PerformLayout();
            flowHomeHeader.PerformLayout();
            tblStats.PerformLayout();
            tileToday.PerformLayout();
            tileOnDuty.PerformLayout();
            tileCheckedIn.PerformLayout();
            tileWalkIns.PerformLayout();
            tblSections.PerformLayout();
            pnlApptSection.PerformLayout();
            flowAppointments.PerformLayout();
            pnlDoctorsSection.PerformLayout();
            flowDoctors.PerformLayout();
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
        private CardPanel tileToday;
        private Label lblStatToday;
        private Label lblStatTodayCaption;
        private Label lblStatTodayHint;
        private CardPanel tileOnDuty;
        private Label lblStatOnDuty;
        private Label lblStatOnDutyCaption;
        private Label lblStatOnDutyHint;
        private CardPanel tileCheckedIn;
        private Label lblStatCheckedIn;
        private Label lblStatCheckedInCaption;
        private Label lblStatCheckedInHint;
        private CardPanel tileWalkIns;
        private Label lblStatWalkIns;
        private Label lblStatWalkInsCaption;
        private Label lblStatWalkInsHint;
        private IdentityBlockView identityBlockHome;
        private TableLayoutPanel tblSections;
        private TableLayoutPanel pnlApptSection;
        private Label lblAppointmentsCaption;
        private FlowLayoutPanel flowAppointments;
        private AppointmentCardView appointmentCardSample1;
        private AppointmentCardView appointmentCardSample2;
        private TableLayoutPanel pnlDoctorsSection;
        private Label lblOnDutyCaption;
        private FlowLayoutPanel flowDoctors;
        private DoctorCardView doctorCardSample1;
        private DoctorCardView doctorCardSample2;
        private DoctorCardView doctorCardSample3;
    }
}
