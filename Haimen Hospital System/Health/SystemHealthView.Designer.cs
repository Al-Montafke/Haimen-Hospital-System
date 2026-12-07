namespace Haimen_Hospital_System
{
    partial class SystemHealthView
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
            lblPageTitle = new Label();
            lblPageSubTitle = new Label();
            pnldivider = new Panel();
            cardHeader = new CardPanel();
            chipOverall = new ChipLabel();
            lblOverall = new Label();
            lblRefreshed = new Label();
            btnCheckAll = new ModernButton();
            hiDatabase = new HealthIndicator();
            hiRegistry = new HealthIndicator();
            hiHashing = new HealthIndicator();
            hiStorage = new HealthIndicator();
            cardHeader.SuspendLayout();
            SuspendLayout();
            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblPageTitle.Location = new Point(0, 0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "System health";
            //
            // lblPageSubTitle
            //
            lblPageSubTitle.AutoSize = true;
            lblPageSubTitle.BackColor = Color.Transparent;
            lblPageSubTitle.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblPageSubTitle.ForeColor = Color.FromArgb(102, 106, 126);
            lblPageSubTitle.Location = new Point(2, 36);
            lblPageSubTitle.Name = "lblPageSubTitle";
            lblPageSubTitle.TabIndex = 1;
            lblPageSubTitle.Text = "Live status of the services the hospital system depends on.";
            //
            // pnldivider
            //
            pnldivider.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnldivider.BackColor = Color.FromArgb(236, 229, 220);
            pnldivider.Location = new Point(0, 64);
            pnldivider.Name = "pnldivider";
            pnldivider.Size = new Size(1324, 1);
            pnldivider.TabIndex = 2;
            //
            // cardHeader
            //
            cardHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cardHeader.BackColor = Color.Transparent;
            cardHeader.Controls.Add(btnCheckAll);
            cardHeader.Controls.Add(lblRefreshed);
            cardHeader.Controls.Add(lblOverall);
            cardHeader.Controls.Add(chipOverall);
            cardHeader.Location = new Point(0, 73);
            cardHeader.Name = "cardHeader";
            cardHeader.Padding = new Padding(22, 16, 22, 20);
            cardHeader.Size = new Size(1324, 112);
            cardHeader.TabIndex = 3;
            //
            // chipOverall
            //
            chipOverall.AutoSize = true;
            chipOverall.BackColor = Color.Transparent;
            chipOverall.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            chipOverall.Location = new Point(28, 20);
            chipOverall.Name = "chipOverall";
            chipOverall.Size = new Size(98, 25);
            chipOverall.TabIndex = 0;
            chipOverall.Text = "Unknown";
            chipOverall.Tone = ChipTone.Muted;
            //
            // lblOverall
            //
            lblOverall.AutoSize = true;
            lblOverall.BackColor = Color.Transparent;
            lblOverall.Font = new Font("Segoe UI Variable Display", 15.75F, FontStyle.Bold);
            lblOverall.ForeColor = Color.FromArgb(43, 45, 66);
            lblOverall.Location = new Point(26, 48);
            lblOverall.Name = "lblOverall";
            lblOverall.TabIndex = 1;
            lblOverall.Text = "Waiting for the first check";
            //
            // lblRefreshed
            //
            lblRefreshed.AutoSize = true;
            lblRefreshed.BackColor = Color.Transparent;
            lblRefreshed.Font = new Font("Segoe UI Variable Text", 9F);
            lblRefreshed.ForeColor = Color.FromArgb(102, 106, 126);
            lblRefreshed.Location = new Point(28, 79);
            lblRefreshed.Name = "lblRefreshed";
            lblRefreshed.TabIndex = 2;
            lblRefreshed.Text = "Not refreshed yet";
            //
            // btnCheckAll
            //
            btnCheckAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCheckAll.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnCheckAll.Location = new Point(1128, 30);
            btnCheckAll.Name = "btnCheckAll";
            btnCheckAll.Size = new Size(168, 44);
            btnCheckAll.TabIndex = 3;
            btnCheckAll.Text = "Check all";
            btnCheckAll.Variant = ButtonVariant.Primary;
            //
            // hiDatabase
            //
            hiDatabase.CriticalThresholdMs = 400;
            hiDatabase.Description = "Patient records and appointments";
            hiDatabase.IconGlyph = "";
            hiDatabase.Location = new Point(0, 193);
            hiDatabase.Name = "hiDatabase";
            hiDatabase.ServiceName = "Database";
            hiDatabase.Size = new Size(654, 232);
            hiDatabase.TabIndex = 4;
            hiDatabase.WarningThresholdMs = 150;
            //
            // hiRegistry
            //
            hiRegistry.CriticalThresholdMs = 1000;
            hiRegistry.Description = "Identity checks against the national ID registry";
            hiRegistry.IconGlyph = "";
            hiRegistry.Location = new Point(670, 193);
            hiRegistry.Name = "hiRegistry";
            hiRegistry.ServiceName = "National Registry Lookup";
            hiRegistry.Size = new Size(654, 232);
            hiRegistry.TabIndex = 5;
            hiRegistry.WarningThresholdMs = 400;
            //
            // hiHashing
            //
            hiHashing.CriticalThresholdMs = 500;
            hiHashing.Description = "Hashes and verifies sign-in passwords";
            hiHashing.IconGlyph = "";
            hiHashing.Location = new Point(0, 433);
            hiHashing.Name = "hiHashing";
            hiHashing.ServiceName = "Password Hashing Service";
            hiHashing.Size = new Size(654, 232);
            hiHashing.TabIndex = 6;
            hiHashing.WarningThresholdMs = 150;
            //
            // hiStorage
            //
            hiStorage.CriticalThresholdMs = 800;
            hiStorage.Description = "Attached files and medical documents";
            hiStorage.IconGlyph = "";
            hiStorage.Location = new Point(670, 433);
            hiStorage.Name = "hiStorage";
            hiStorage.ServiceName = "Storage";
            hiStorage.Size = new Size(654, 232);
            hiStorage.TabIndex = 7;
            hiStorage.WarningThresholdMs = 250;
            //
            // SystemHealthView
            //
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(hiStorage);
            Controls.Add(hiHashing);
            Controls.Add(hiRegistry);
            Controls.Add(hiDatabase);
            Controls.Add(cardHeader);
            Controls.Add(pnldivider);
            Controls.Add(lblPageSubTitle);
            Controls.Add(lblPageTitle);
            Name = "SystemHealthView";
            Size = new Size(1324, 808);
            cardHeader.ResumeLayout(false);
            cardHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPageTitle;
        private Label lblPageSubTitle;
        private Panel pnldivider;
        private CardPanel cardHeader;
        private ChipLabel chipOverall;
        private Label lblOverall;
        private Label lblRefreshed;
        private ModernButton btnCheckAll;
        private HealthIndicator hiDatabase;
        private HealthIndicator hiRegistry;
        private HealthIndicator hiHashing;
        private HealthIndicator hiStorage;
    }
}
