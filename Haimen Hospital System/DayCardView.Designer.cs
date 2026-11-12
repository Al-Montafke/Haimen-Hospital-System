namespace Haimen_Hospital_System
{
    partial class DayCardView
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
            lblTimeEnd = new Label();
            lblTimeStart = new Label();
            picClock = new PictureBox();
            lblDayName = new Label();
            cardRoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picClock).BeginInit();
            SuspendLayout();
            //
            // cardRoot
            //
            cardRoot.BackColor = Color.White;
            cardRoot.Controls.Add(lblTimeEnd);
            cardRoot.Controls.Add(lblTimeStart);
            cardRoot.Controls.Add(picClock);
            cardRoot.Controls.Add(lblDayName);
            cardRoot.Dock = DockStyle.Fill;
            cardRoot.HoverLift = true;
            cardRoot.Location = new Point(0, 0);
            cardRoot.Name = "cardRoot";
            cardRoot.Radius = 12;
            cardRoot.Size = new Size(62, 98);
            cardRoot.TabIndex = 0;
            //
            // lblTimeEnd
            //
            lblTimeEnd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTimeEnd.BackColor = Color.Transparent;
            lblTimeEnd.Font = new Font("Segoe UI Variable Text", 8.5F);
            lblTimeEnd.ForeColor = Color.FromArgb(102, 106, 126);
            lblTimeEnd.Location = new Point(6, 69);
            lblTimeEnd.Name = "lblTimeEnd";
            lblTimeEnd.Size = new Size(50, 15);
            lblTimeEnd.TabIndex = 3;
            lblTimeEnd.Text = "16:00";
            lblTimeEnd.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTimeStart
            //
            lblTimeStart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTimeStart.BackColor = Color.Transparent;
            lblTimeStart.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblTimeStart.ForeColor = Color.FromArgb(43, 45, 66);
            lblTimeStart.Location = new Point(6, 54);
            lblTimeStart.Name = "lblTimeStart";
            lblTimeStart.Size = new Size(50, 16);
            lblTimeStart.TabIndex = 2;
            lblTimeStart.Text = "09:00";
            lblTimeStart.TextAlign = ContentAlignment.MiddleCenter;
            //
            // picClock
            //
            picClock.Anchor = AnchorStyles.Top;
            picClock.BackColor = Color.Transparent;
            picClock.Image = Properties.Resources.Clock_icon;
            picClock.Location = new Point(19, 28);
            picClock.Name = "picClock";
            picClock.Size = new Size(24, 24);
            picClock.SizeMode = PictureBoxSizeMode.Zoom;
            picClock.TabIndex = 1;
            picClock.TabStop = false;
            //
            // lblDayName
            //
            lblDayName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDayName.BackColor = Color.Transparent;
            lblDayName.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblDayName.ForeColor = Color.FromArgb(43, 45, 66);
            lblDayName.Location = new Point(6, 8);
            lblDayName.Name = "lblDayName";
            lblDayName.Size = new Size(50, 18);
            lblDayName.TabIndex = 0;
            lblDayName.Text = "Saturday";
            lblDayName.TextAlign = ContentAlignment.MiddleCenter;
            //
            // DayCardView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(cardRoot);
            Margin = new Padding(3, 3, 6, 3);
            Name = "DayCardView";
            Size = new Size(62, 98);
            cardRoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picClock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CardPanel cardRoot;
        private Label lblTimeEnd;
        private Label lblTimeStart;
        private PictureBox picClock;
        private Label lblDayName;
    }
}
