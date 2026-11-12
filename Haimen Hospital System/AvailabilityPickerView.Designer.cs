namespace Haimen_Hospital_System
{
    partial class AvailabilityPickerView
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
            tblPicker = new TableLayoutPanel();
            lblTimeTableTitle = new Label();
            tblDoctor = new TableLayoutPanel();
            picDoctor = new RoundPicture();
            flowDocText = new FlowLayoutPanel();
            lblDocNameCap = new Label();
            lbldocname = new Label();
            lblProfessionCap = new Label();
            lblprofession = new Label();
            tblNav = new TableLayoutPanel();
            btnPrevMonth = new ModernButton();
            btnPrevWeek = new ModernButton();
            lblMonth = new Label();
            btnNextWeek = new ModernButton();
            btnNextMonth = new ModernButton();
            flowDays = new TableLayoutPanel();
            dayCardView1 = new DayCardView();
            dayCardView2 = new DayCardView();
            dayCardView3 = new DayCardView();
            dayCardView4 = new DayCardView();
            dayCardView5 = new DayCardView();
            dayCardView6 = new DayCardView();
            dayCardView7 = new DayCardView();
            btnTip = new ToolTip(components);
            tblPicker.SuspendLayout();
            tblDoctor.SuspendLayout();
            flowDocText.SuspendLayout();
            tblNav.SuspendLayout();
            flowDays.SuspendLayout();
            SuspendLayout();
            //
            // tblPicker
            //
            tblPicker.Dock = DockStyle.Fill;
            tblPicker.BackColor = Color.Transparent;
            tblPicker.Margin = new Padding(0, 0, 0, 0);
            tblPicker.ColumnCount = 1;
            tblPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPicker.RowCount = 4;
            tblPicker.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblPicker.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            tblPicker.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tblPicker.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            tblPicker.Controls.Add(lblTimeTableTitle, 0, 0);
            tblPicker.Controls.Add(tblDoctor, 0, 1);
            tblPicker.Controls.Add(tblNav, 0, 2);
            tblPicker.Controls.Add(flowDays, 0, 3);
            tblPicker.Name = "tblPicker";
            tblPicker.TabIndex = 0;
            //
            // lblTimeTableTitle
            //
            lblTimeTableTitle.Anchor = AnchorStyles.Left;
            lblTimeTableTitle.AutoSize = true;
            lblTimeTableTitle.BackColor = Color.Transparent;
            lblTimeTableTitle.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblTimeTableTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblTimeTableTitle.Margin = new Padding(0, 2, 0, 10);
            lblTimeTableTitle.Text = "Working timetable";
            lblTimeTableTitle.Name = "lblTimeTableTitle";
            lblTimeTableTitle.TabIndex = 1;
            //
            // tblDoctor
            //
            tblDoctor.Dock = DockStyle.Fill;
            tblDoctor.BackColor = Color.Transparent;
            tblDoctor.Margin = new Padding(0, 0, 0, 8);
            tblDoctor.ColumnCount = 2;
            tblDoctor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tblDoctor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDoctor.RowCount = 1;
            tblDoctor.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tblDoctor.Controls.Add(picDoctor, 0, 0);
            tblDoctor.Controls.Add(flowDocText, 1, 0);
            tblDoctor.Name = "tblDoctor";
            tblDoctor.TabIndex = 2;
            //
            // picDoctor
            //
            picDoctor.Anchor = AnchorStyles.Left;
            picDoctor.Circle = false;
            picDoctor.Radius = 16;
            picDoctor.Size = new Size(72, 72);
            picDoctor.Name = "picDoctor";
            picDoctor.TabIndex = 3;
            //
            // flowDocText
            //
            flowDocText.Dock = DockStyle.Fill;
            flowDocText.BackColor = Color.Transparent;
            flowDocText.FlowDirection = FlowDirection.TopDown;
            flowDocText.Margin = new Padding(12, 0, 0, 0);
            flowDocText.WrapContents = false;
            flowDocText.Controls.Add(lblDocNameCap);
            flowDocText.Controls.Add(lbldocname);
            flowDocText.Controls.Add(lblProfessionCap);
            flowDocText.Controls.Add(lblprofession);
            flowDocText.Name = "flowDocText";
            flowDocText.TabIndex = 4;
            //
            // lblDocNameCap
            //
            lblDocNameCap.AutoSize = true;
            lblDocNameCap.BackColor = Color.Transparent;
            lblDocNameCap.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblDocNameCap.ForeColor = Color.FromArgb(102, 106, 126);
            lblDocNameCap.Margin = new Padding(0, 4, 0, 0);
            lblDocNameCap.Text = "DOCTOR'S NAME";
            lblDocNameCap.Name = "lblDocNameCap";
            lblDocNameCap.TabIndex = 5;
            //
            // lbldocname
            //
            lbldocname.AutoSize = true;
            lbldocname.BackColor = Color.Transparent;
            lbldocname.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            lbldocname.ForeColor = Color.FromArgb(43, 45, 66);
            lbldocname.Margin = new Padding(0, 0, 0, 8);
            lbldocname.Text = "-";
            lbldocname.Name = "lbldocname";
            lbldocname.TabIndex = 6;
            //
            // lblProfessionCap
            //
            lblProfessionCap.AutoSize = true;
            lblProfessionCap.BackColor = Color.Transparent;
            lblProfessionCap.Font = new Font("Segoe UI Variable Text", 8.25F, FontStyle.Bold);
            lblProfessionCap.ForeColor = Color.FromArgb(102, 106, 126);
            lblProfessionCap.Margin = new Padding(0, 0, 0, 0);
            lblProfessionCap.Text = "PROFESSION";
            lblProfessionCap.Name = "lblProfessionCap";
            lblProfessionCap.TabIndex = 7;
            //
            // lblprofession
            //
            lblprofession.AutoSize = true;
            lblprofession.BackColor = Color.Transparent;
            lblprofession.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblprofession.ForeColor = Color.FromArgb(43, 45, 66);
            lblprofession.Margin = new Padding(0, 0, 0, 0);
            lblprofession.Text = "-";
            lblprofession.Name = "lblprofession";
            lblprofession.TabIndex = 8;
            //
            // tblNav
            //
            tblNav.Dock = DockStyle.Fill;
            tblNav.BackColor = Color.Transparent;
            tblNav.Margin = new Padding(0, 0, 0, 8);
            tblNav.ColumnCount = 5;
            tblNav.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tblNav.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tblNav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblNav.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tblNav.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tblNav.RowCount = 1;
            tblNav.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblNav.Controls.Add(btnPrevMonth, 0, 0);
            tblNav.Controls.Add(btnPrevWeek, 1, 0);
            tblNav.Controls.Add(lblMonth, 2, 0);
            tblNav.Controls.Add(btnNextWeek, 3, 0);
            tblNav.Controls.Add(btnNextMonth, 4, 0);
            tblNav.Name = "tblNav";
            tblNav.TabIndex = 9;
            //
            // btnPrevMonth
            //
            btnPrevMonth.Dock = DockStyle.Fill;
            btnPrevMonth.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnPrevMonth.Margin = new Padding(0, 4, 0, 4);
            btnPrevMonth.Radius = 10;
            btnPrevMonth.Size = new Size(40, 36);
            btnPrevMonth.Text = "";
            btnPrevMonth.Variant = ButtonVariant.Ghost;
            btnPrevMonth.Name = "btnPrevMonth";
            btnPrevMonth.TabIndex = 10;
            btnTip.SetToolTip(btnPrevMonth, "Previous Month");
            //
            // btnPrevWeek
            //
            btnPrevWeek.Dock = DockStyle.Fill;
            btnPrevWeek.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnPrevWeek.Margin = new Padding(0, 4, 0, 4);
            btnPrevWeek.Radius = 10;
            btnPrevWeek.Size = new Size(40, 36);
            btnPrevWeek.Text = "";
            btnPrevWeek.Variant = ButtonVariant.Ghost;
            btnPrevWeek.Name = "btnPrevWeek";
            btnPrevWeek.TabIndex = 11;
            btnTip.SetToolTip(btnPrevWeek, "Previous Week");
            //
            // lblMonth
            //
            lblMonth.Dock = DockStyle.Fill;
            lblMonth.BackColor = Color.Transparent;
            lblMonth.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold);
            lblMonth.ForeColor = Color.FromArgb(43, 45, 66);
            lblMonth.TextAlign = ContentAlignment.MiddleCenter;
            lblMonth.Text = "November 2026";
            lblMonth.Name = "lblMonth";
            lblMonth.TabIndex = 12;
            //
            // btnNextWeek
            //
            btnNextWeek.Dock = DockStyle.Fill;
            btnNextWeek.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnNextWeek.Margin = new Padding(0, 4, 0, 4);
            btnNextWeek.Radius = 10;
            btnNextWeek.Size = new Size(40, 36);
            btnNextWeek.Text = "";
            btnNextWeek.Variant = ButtonVariant.Ghost;
            btnNextWeek.Name = "btnNextWeek";
            btnNextWeek.TabIndex = 13;
            btnTip.SetToolTip(btnNextWeek, "Next Week");
            //
            // btnNextMonth
            //
            btnNextMonth.Dock = DockStyle.Fill;
            btnNextMonth.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnNextMonth.Margin = new Padding(0, 4, 0, 4);
            btnNextMonth.Radius = 10;
            btnNextMonth.Size = new Size(40, 36);
            btnNextMonth.Text = "";
            btnNextMonth.Variant = ButtonVariant.Ghost;
            btnNextMonth.Name = "btnNextMonth";
            btnNextMonth.TabIndex = 14;
            btnTip.SetToolTip(btnNextMonth, "Next Month");
            //
            // flowDays
            //
            flowDays.Dock = DockStyle.Fill;
            flowDays.BackColor = Color.Transparent;
            flowDays.Margin = new Padding(0, 0, 0, 0);
            flowDays.ColumnCount = 7;
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28F));
            flowDays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.32F));
            flowDays.RowCount = 1;
            flowDays.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            flowDays.Controls.Add(dayCardView1, 0, 0);
            flowDays.Controls.Add(dayCardView2, 1, 0);
            flowDays.Controls.Add(dayCardView3, 2, 0);
            flowDays.Controls.Add(dayCardView4, 3, 0);
            flowDays.Controls.Add(dayCardView5, 4, 0);
            flowDays.Controls.Add(dayCardView6, 5, 0);
            flowDays.Controls.Add(dayCardView7, 6, 0);
            flowDays.Name = "flowDays";
            flowDays.TabIndex = 15;
            //
            // dayCardView1
            //
            dayCardView1.DayName = "Thu 12";
            dayCardView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView1.Margin = new Padding(0, 0, 6, 0);
            dayCardView1.Size = new Size(62, 98);
            dayCardView1.TimeEnd = "16:00";
            dayCardView1.TimeStart = "09:00";
            dayCardView1.Name = "dayCardView1";
            dayCardView1.TabIndex = 16;
            //
            // dayCardView2
            //
            dayCardView2.DayName = "Fri 13";
            dayCardView2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView2.Margin = new Padding(0, 0, 6, 0);
            dayCardView2.Size = new Size(62, 98);
            dayCardView2.TimeEnd = "16:00";
            dayCardView2.TimeStart = "09:00";
            dayCardView2.Name = "dayCardView2";
            dayCardView2.TabIndex = 17;
            //
            // dayCardView3
            //
            dayCardView3.DayName = "Sat 14";
            dayCardView3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView3.Margin = new Padding(0, 0, 6, 0);
            dayCardView3.Size = new Size(62, 98);
            dayCardView3.TimeEnd = "12:00";
            dayCardView3.TimeStart = "09:00";
            dayCardView3.Name = "dayCardView3";
            dayCardView3.TabIndex = 18;
            //
            // dayCardView4
            //
            dayCardView4.DayName = "Sun 15";
            dayCardView4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView4.Margin = new Padding(0, 0, 6, 0);
            dayCardView4.Size = new Size(62, 98);
            dayCardView4.TimeEnd = "off";
            dayCardView4.TimeStart = "Day";
            dayCardView4.Name = "dayCardView4";
            dayCardView4.TabIndex = 19;
            //
            // dayCardView5
            //
            dayCardView5.DayName = "Mon 16";
            dayCardView5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView5.Margin = new Padding(0, 0, 6, 0);
            dayCardView5.Size = new Size(62, 98);
            dayCardView5.TimeEnd = "16:00";
            dayCardView5.TimeStart = "09:00";
            dayCardView5.Name = "dayCardView5";
            dayCardView5.TabIndex = 20;
            //
            // dayCardView6
            //
            dayCardView6.DayName = "Tue 17";
            dayCardView6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView6.Margin = new Padding(0, 0, 6, 0);
            dayCardView6.Size = new Size(62, 98);
            dayCardView6.TimeEnd = "16:00";
            dayCardView6.TimeStart = "09:00";
            dayCardView6.Name = "dayCardView6";
            dayCardView6.TabIndex = 21;
            //
            // dayCardView7
            //
            dayCardView7.DayName = "Wed 18";
            dayCardView7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dayCardView7.Margin = new Padding(0, 0, 6, 0);
            dayCardView7.Size = new Size(62, 98);
            dayCardView7.TimeEnd = "16:00";
            dayCardView7.TimeStart = "09:00";
            dayCardView7.Name = "dayCardView7";
            dayCardView7.TabIndex = 22;
            //
            // btnTip
            //
            //
            // AvailabilityPickerView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.Transparent;
            Size = new Size(480, 330);
            MinimumSize = new Size(400, 330);
            Controls.Add(tblPicker);
            Name = "AvailabilityPickerView";
            tblPicker.ResumeLayout(false);
            tblDoctor.ResumeLayout(false);
            flowDocText.ResumeLayout(false);
            tblNav.ResumeLayout(false);
            flowDays.ResumeLayout(false);
            tblPicker.PerformLayout();
            tblDoctor.PerformLayout();
            flowDocText.PerformLayout();
            tblNav.PerformLayout();
            flowDays.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblPicker;
        private Label lblTimeTableTitle;
        private TableLayoutPanel tblDoctor;
        private RoundPicture picDoctor;
        private FlowLayoutPanel flowDocText;
        private Label lblDocNameCap;
        private Label lbldocname;
        private Label lblProfessionCap;
        private Label lblprofession;
        private TableLayoutPanel tblNav;
        private ModernButton btnPrevMonth;
        private ModernButton btnPrevWeek;
        private Label lblMonth;
        private ModernButton btnNextWeek;
        private ModernButton btnNextMonth;
        private TableLayoutPanel flowDays;
        private DayCardView dayCardView1;
        private DayCardView dayCardView2;
        private DayCardView dayCardView3;
        private DayCardView dayCardView4;
        private DayCardView dayCardView5;
        private DayCardView dayCardView6;
        private DayCardView dayCardView7;
        private ToolTip btnTip;
    }
}
