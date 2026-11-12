namespace Haimen_Hospital_System
{
    partial class AppointmentCardView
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
            btncncl = new ModernButton();
            btnrviw = new ModernButton();
            btnresched = new ModernButton();
            tblApptDetails = new TableLayoutPanel();
            lblDocCaption = new Label();
            lbldate = new Label();
            lblDateCaption = new Label();
            lbldocname = new Label();
            lblBookedCaption = new Label();
            lblbookat = new Label();
            lblStatusCaption = new Label();
            lblstatus = new ChipLabel();
            lblReasonCaption = new Label();
            lblrsn = new Label();
            flowApptTitle = new FlowLayoutPanel();
            lblAppointmentNo = new Label();
            lblappno = new Label();
            pnlDateBadge = new CardPanel();
            lblBadgeDay = new Label();
            lblBadgeMonth = new Label();
            cardRoot.SuspendLayout();
            tblApptDetails.SuspendLayout();
            flowApptTitle.SuspendLayout();
            pnlDateBadge.SuspendLayout();
            SuspendLayout();
            //
            // cardRoot
            //
            cardRoot.BackColor = Color.White;
            cardRoot.Controls.Add(btncncl);
            cardRoot.Controls.Add(btnrviw);
            cardRoot.Controls.Add(btnresched);
            cardRoot.Controls.Add(tblApptDetails);
            cardRoot.Controls.Add(flowApptTitle);
            cardRoot.Controls.Add(pnlDateBadge);
            cardRoot.Dock = DockStyle.Fill;
            cardRoot.HoverLift = true;
            cardRoot.Location = new Point(0, 0);
            cardRoot.Name = "cardRoot";
            cardRoot.Size = new Size(470, 180);
            cardRoot.TabIndex = 0;
            //
            // btncncl
            //
            btncncl.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btncncl.Location = new Point(306, 126);
            btncncl.Name = "btncncl";
            btncncl.Size = new Size(88, 32);
            btncncl.TabIndex = 5;
            btncncl.Text = "Cancel";
            btncncl.Variant = ButtonVariant.Danger;
            //
            // btnrviw
            //
            btnrviw.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btnrviw.Location = new Point(208, 126);
            btnrviw.Name = "btnrviw";
            btnrviw.Size = new Size(88, 32);
            btnrviw.TabIndex = 4;
            btnrviw.Text = "Review";
            btnrviw.Variant = ButtonVariant.Ghost;
            //
            // btnresched
            //
            btnresched.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            btnresched.Location = new Point(90, 126);
            btnresched.Name = "btnresched";
            btnresched.Size = new Size(108, 32);
            btnresched.TabIndex = 3;
            btnresched.Text = "Reschedule";
            btnresched.Variant = ButtonVariant.Soft;
            //
            // tblApptDetails
            //
            tblApptDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblApptDetails.BackColor = Color.Transparent;
            tblApptDetails.ColumnCount = 4;
            tblApptDetails.ColumnStyles.Add(new ColumnStyle());
            tblApptDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblApptDetails.ColumnStyles.Add(new ColumnStyle());
            tblApptDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblApptDetails.Controls.Add(lblDocCaption, 0, 0);
            tblApptDetails.Controls.Add(lbldate, 1, 0);
            tblApptDetails.Controls.Add(lblDateCaption, 2, 0);
            tblApptDetails.Controls.Add(lbldocname, 3, 0);
            tblApptDetails.Controls.Add(lblBookedCaption, 0, 1);
            tblApptDetails.Controls.Add(lblbookat, 1, 1);
            tblApptDetails.Controls.Add(lblStatusCaption, 2, 1);
            tblApptDetails.Controls.Add(lblstatus, 3, 1);
            tblApptDetails.Controls.Add(lblReasonCaption, 0, 2);
            tblApptDetails.Controls.Add(lblrsn, 1, 2);
            tblApptDetails.Location = new Point(90, 46);
            tblApptDetails.Margin = new Padding(0);
            tblApptDetails.Name = "tblApptDetails";
            tblApptDetails.RowCount = 3;
            tblApptDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblApptDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tblApptDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblApptDetails.Size = new Size(350, 76);
            tblApptDetails.TabIndex = 2;
            //
            // lblDocCaption
            //
            lblDocCaption.Anchor = AnchorStyles.Left;
            lblDocCaption.AutoSize = true;
            lblDocCaption.BackColor = Color.Transparent;
            lblDocCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDocCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDocCaption.Location = new Point(0, 4);
            lblDocCaption.Margin = new Padding(0, 0, 12, 0);
            lblDocCaption.Name = "lblDocCaption";
            lblDocCaption.Size = new Size(42, 16);
            lblDocCaption.TabIndex = 0;
            lblDocCaption.Text = "Doctor";
            //
            // lbldate
            //
            lbldate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbldate.AutoEllipsis = true;
            lbldate.BackColor = Color.Transparent;
            lbldate.Font = new Font("Segoe UI Variable Text", 9.75F);
            lbldate.ForeColor = Color.FromArgb(43, 45, 66);
            lbldate.Location = new Point(70, 3);
            lbldate.Margin = new Padding(0, 0, 8, 0);
            lbldate.Name = "lbldate";
            lbldate.Size = new Size(100, 18);
            lbldate.TabIndex = 1;
            lbldate.Text = "Dr. Samir Haddad";
            //
            // lblDateCaption
            //
            lblDateCaption.Anchor = AnchorStyles.Left;
            lblDateCaption.AutoSize = true;
            lblDateCaption.BackColor = Color.Transparent;
            lblDateCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDateCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblDateCaption.Location = new Point(178, 4);
            lblDateCaption.Margin = new Padding(0, 0, 12, 0);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Size = new Size(30, 16);
            lblDateCaption.TabIndex = 2;
            lblDateCaption.Text = "Date";
            //
            // lbldocname
            //
            lbldocname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lbldocname.AutoEllipsis = true;
            lbldocname.BackColor = Color.Transparent;
            lbldocname.Font = new Font("Segoe UI Variable Text", 9.75F);
            lbldocname.ForeColor = Color.FromArgb(43, 45, 66);
            lbldocname.Location = new Point(220, 3);
            lbldocname.Margin = new Padding(0);
            lbldocname.Name = "lbldocname";
            lbldocname.Size = new Size(130, 18);
            lbldocname.TabIndex = 3;
            lbldocname.Text = "13 Nov 2026, 10:30";
            //
            // lblBookedCaption
            //
            lblBookedCaption.Anchor = AnchorStyles.Left;
            lblBookedCaption.AutoSize = true;
            lblBookedCaption.BackColor = Color.Transparent;
            lblBookedCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblBookedCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblBookedCaption.Location = new Point(0, 30);
            lblBookedCaption.Margin = new Padding(0, 0, 12, 0);
            lblBookedCaption.Name = "lblBookedCaption";
            lblBookedCaption.Size = new Size(58, 16);
            lblBookedCaption.TabIndex = 4;
            lblBookedCaption.Text = "Booked at";
            //
            // lblbookat
            //
            lblbookat.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblbookat.AutoEllipsis = true;
            lblbookat.BackColor = Color.Transparent;
            lblbookat.Font = new Font("Segoe UI Variable Text", 9.75F);
            lblbookat.ForeColor = Color.FromArgb(43, 45, 66);
            lblbookat.Location = new Point(70, 29);
            lblbookat.Margin = new Padding(0, 0, 8, 0);
            lblbookat.Name = "lblbookat";
            lblbookat.Size = new Size(100, 18);
            lblbookat.TabIndex = 5;
            lblbookat.Text = "02 Nov 2026";
            //
            // lblStatusCaption
            //
            lblStatusCaption.Anchor = AnchorStyles.Left;
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.BackColor = Color.Transparent;
            lblStatusCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblStatusCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblStatusCaption.Location = new Point(178, 30);
            lblStatusCaption.Margin = new Padding(0, 0, 12, 0);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(38, 16);
            lblStatusCaption.TabIndex = 6;
            lblStatusCaption.Text = "Status";
            //
            // lblstatus
            //
            lblstatus.Anchor = AnchorStyles.Left;
            lblstatus.AutoSize = true;
            lblstatus.BackColor = Color.Transparent;
            lblstatus.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblstatus.Location = new Point(220, 28);
            lblstatus.Margin = new Padding(0);
            lblstatus.Name = "lblstatus";
            lblstatus.Size = new Size(80, 24);
            lblstatus.TabIndex = 7;
            lblstatus.Text = "Booked";
            //
            // lblReasonCaption
            //
            lblReasonCaption.Anchor = AnchorStyles.Left;
            lblReasonCaption.AutoSize = true;
            lblReasonCaption.BackColor = Color.Transparent;
            lblReasonCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblReasonCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblReasonCaption.Location = new Point(0, 56);
            lblReasonCaption.Margin = new Padding(0, 0, 12, 0);
            lblReasonCaption.Name = "lblReasonCaption";
            lblReasonCaption.Size = new Size(46, 16);
            lblReasonCaption.TabIndex = 8;
            lblReasonCaption.Text = "Reason";
            //
            // lblrsn
            //
            tblApptDetails.SetColumnSpan(lblrsn, 3);
            lblrsn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblrsn.AutoEllipsis = true;
            lblrsn.BackColor = Color.Transparent;
            lblrsn.Font = new Font("Segoe UI Variable Text", 9.75F);
            lblrsn.ForeColor = Color.FromArgb(43, 45, 66);
            lblrsn.Location = new Point(70, 55);
            lblrsn.Margin = new Padding(0);
            lblrsn.Name = "lblrsn";
            lblrsn.Size = new Size(280, 18);
            lblrsn.TabIndex = 9;
            lblrsn.Text = "Annual health check-up";
            //
            // flowApptTitle
            //
            flowApptTitle.BackColor = Color.Transparent;
            flowApptTitle.Controls.Add(lblAppointmentNo);
            flowApptTitle.Controls.Add(lblappno);
            flowApptTitle.Location = new Point(90, 18);
            flowApptTitle.Margin = new Padding(0);
            flowApptTitle.Name = "flowApptTitle";
            flowApptTitle.Size = new Size(300, 24);
            flowApptTitle.TabIndex = 1;
            flowApptTitle.WrapContents = false;
            //
            // lblAppointmentNo
            //
            lblAppointmentNo.Anchor = AnchorStyles.Left;
            lblAppointmentNo.AutoSize = true;
            lblAppointmentNo.BackColor = Color.Transparent;
            lblAppointmentNo.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblAppointmentNo.ForeColor = Color.FromArgb(102, 106, 126);
            lblAppointmentNo.Location = new Point(0, 4);
            lblAppointmentNo.Margin = new Padding(0, 0, 8, 0);
            lblAppointmentNo.Name = "lblAppointmentNo";
            lblAppointmentNo.Size = new Size(100, 16);
            lblAppointmentNo.TabIndex = 0;
            lblAppointmentNo.Text = "Appointment No";
            //
            // lblappno
            //
            lblappno.Anchor = AnchorStyles.Left;
            lblappno.AutoSize = true;
            lblappno.BackColor = Color.Transparent;
            lblappno.Font = new Font("Segoe UI Variable Text", 11F, FontStyle.Bold);
            lblappno.ForeColor = Color.FromArgb(43, 45, 66);
            lblappno.Location = new Point(108, 2);
            lblappno.Margin = new Padding(0);
            lblappno.Name = "lblappno";
            lblappno.Size = new Size(70, 20);
            lblappno.TabIndex = 1;
            lblappno.Text = "APT-1042";
            //
            // pnlDateBadge
            //
            pnlDateBadge.BackColor = Color.Transparent;
            pnlDateBadge.BorderColor = Color.FromArgb(251, 230, 222);
            pnlDateBadge.CardColor = Color.FromArgb(251, 230, 222);
            pnlDateBadge.Controls.Add(lblBadgeDay);
            pnlDateBadge.Controls.Add(lblBadgeMonth);
            pnlDateBadge.Location = new Point(24, 20);
            pnlDateBadge.Name = "pnlDateBadge";
            pnlDateBadge.Radius = 12;
            pnlDateBadge.Shadow = false;
            pnlDateBadge.Size = new Size(54, 58);
            pnlDateBadge.TabIndex = 0;
            //
            // lblBadgeDay
            //
            lblBadgeDay.BackColor = Color.Transparent;
            lblBadgeDay.Font = new Font("Segoe UI Variable Display", 15.75F, FontStyle.Bold);
            lblBadgeDay.ForeColor = Color.FromArgb(179, 78, 48);
            lblBadgeDay.Location = new Point(0, 22);
            lblBadgeDay.Name = "lblBadgeDay";
            lblBadgeDay.Size = new Size(54, 28);
            lblBadgeDay.TabIndex = 1;
            lblBadgeDay.Text = "13";
            lblBadgeDay.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblBadgeMonth
            //
            lblBadgeMonth.BackColor = Color.Transparent;
            lblBadgeMonth.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblBadgeMonth.ForeColor = Color.FromArgb(179, 78, 48);
            lblBadgeMonth.Location = new Point(0, 7);
            lblBadgeMonth.Name = "lblBadgeMonth";
            lblBadgeMonth.Size = new Size(54, 16);
            lblBadgeMonth.TabIndex = 0;
            lblBadgeMonth.Text = "NOV";
            lblBadgeMonth.TextAlign = ContentAlignment.MiddleCenter;
            //
            // AppointmentCardView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(cardRoot);
            Font = new Font("Segoe UI Variable Text", 9F);
            Name = "AppointmentCardView";
            Size = new Size(470, 180);
            cardRoot.ResumeLayout(false);
            tblApptDetails.ResumeLayout(false);
            tblApptDetails.PerformLayout();
            flowApptTitle.ResumeLayout(false);
            flowApptTitle.PerformLayout();
            pnlDateBadge.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CardPanel cardRoot;
        private ModernButton btncncl;
        private ModernButton btnrviw;
        private ModernButton btnresched;
        private TableLayoutPanel tblApptDetails;
        private Label lblDocCaption;
        private Label lbldate;
        private Label lblDateCaption;
        private Label lbldocname;
        private Label lblBookedCaption;
        private Label lblbookat;
        private Label lblStatusCaption;
        private ChipLabel lblstatus;
        private Label lblReasonCaption;
        private Label lblrsn;
        private FlowLayoutPanel flowApptTitle;
        private Label lblAppointmentNo;
        private Label lblappno;
        private CardPanel pnlDateBadge;
        private Label lblBadgeDay;
        private Label lblBadgeMonth;
    }
}
