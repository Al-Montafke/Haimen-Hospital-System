namespace Haimen_Hospital_System
{
    partial class DoctorCardView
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
            btnChooseDoctor = new ModernButton();
            lblRoom = new ChipLabel();
            lblProfession = new Label();
            lblDoctorName = new Label();
            picDoctor = new RoundPicture();
            cardRoot.SuspendLayout();
            SuspendLayout();
            //
            // cardRoot
            //
            cardRoot.BackColor = Color.White;
            cardRoot.Controls.Add(btnChooseDoctor);
            cardRoot.Controls.Add(lblRoom);
            cardRoot.Controls.Add(lblProfession);
            cardRoot.Controls.Add(lblDoctorName);
            cardRoot.Controls.Add(picDoctor);
            cardRoot.Dock = DockStyle.Fill;
            cardRoot.HoverLift = true;
            cardRoot.Location = new Point(0, 0);
            cardRoot.Name = "cardRoot";
            cardRoot.Size = new Size(494, 94);
            cardRoot.TabIndex = 0;
            //
            // btnChooseDoctor
            //
            btnChooseDoctor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChooseDoctor.Font = new Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold);
            btnChooseDoctor.Location = new Point(380, 26);
            btnChooseDoctor.Name = "btnChooseDoctor";
            btnChooseDoctor.Size = new Size(88, 36);
            btnChooseDoctor.TabIndex = 4;
            btnChooseDoctor.Text = "Select";
            //
            // lblRoom
            //
            lblRoom.AutoSize = true;
            lblRoom.BackColor = Color.Transparent;
            lblRoom.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblRoom.Location = new Point(96, 55);
            lblRoom.Name = "lblRoom";
            lblRoom.ShowDot = false;
            lblRoom.Size = new Size(54, 25);
            lblRoom.TabIndex = 3;
            lblRoom.Text = "R301";
            lblRoom.Tone = ChipTone.Muted;
            //
            // lblProfession
            //
            lblProfession.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProfession.AutoEllipsis = true;
            lblProfession.BackColor = Color.Transparent;
            lblProfession.Font = new Font("Segoe UI Variable Text", 10F);
            lblProfession.ForeColor = Color.FromArgb(102, 106, 126);
            lblProfession.Location = new Point(96, 32);
            lblProfession.Name = "lblProfession";
            lblProfession.Size = new Size(260, 20);
            lblProfession.TabIndex = 2;
            lblProfession.Text = "Surgeon";
            //
            // lblDoctorName
            //
            lblDoctorName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDoctorName.AutoEllipsis = true;
            lblDoctorName.BackColor = Color.Transparent;
            lblDoctorName.Font = new Font("Segoe UI Variable Text", 11F, FontStyle.Bold);
            lblDoctorName.ForeColor = Color.FromArgb(43, 45, 66);
            lblDoctorName.Location = new Point(96, 9);
            lblDoctorName.Name = "lblDoctorName";
            lblDoctorName.Size = new Size(260, 24);
            lblDoctorName.TabIndex = 1;
            lblDoctorName.Text = "Drake Remoray";
            //
            // picDoctor
            //
            picDoctor.BackColor = Color.Transparent;
            picDoctor.Location = new Point(24, 14);
            picDoctor.Name = "picDoctor";
            picDoctor.Size = new Size(60, 60);
            picDoctor.TabIndex = 0;
            picDoctor.TabStop = false;
            //
            // DoctorCardView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(cardRoot);
            Font = new Font("Segoe UI Variable Text", 9F);
            Name = "DoctorCardView";
            Size = new Size(494, 94);
            cardRoot.ResumeLayout(false);
            cardRoot.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CardPanel cardRoot;
        private ModernButton btnChooseDoctor;
        private ChipLabel lblRoom;
        private Label lblProfession;
        private Label lblDoctorName;
        private RoundPicture picDoctor;
    }
}
