namespace Haimen_Hospital_System
{
    partial class ResetPasswordDialog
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
            errorProvider = new ErrorProvider(components);
            txtResetEmail = new RoundedInput();
            txtNewPassword = new RoundedInput();
            txtConfirmPassword = new RoundedInput();
            tblRoot = new TableLayoutPanel();
            flowDialogHeader = new FlowLayoutPanel();
            lblResetTitle = new Label();
            lblResetSub = new Label();
            pnlResetTopDivider = new Panel();
            pnlResetEmail = new Panel();
            lblResetEmailCaption = new Label();
            pnlResetNew = new Panel();
            lblNewPasswordCaption = new Label();
            pnlResetConfirm = new Panel();
            lblConfirmPasswordCaption = new Label();
            pnlResetSpacer = new Panel();
            pnlResetBottomDivider = new Panel();
            flowDialogButtons = new FlowLayoutPanel();
            btnResetConfirm = new ModernButton();
            btnResetCancel = new ModernButton();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tblRoot.SuspendLayout();
            flowDialogHeader.SuspendLayout();
            pnlResetEmail.SuspendLayout();
            pnlResetNew.SuspendLayout();
            pnlResetConfirm.SuspendLayout();
            flowDialogButtons.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // txtResetEmail
            // 
            txtResetEmail.Dock = DockStyle.Fill;
            errorProvider.SetIconPadding(txtResetEmail, -32);
            txtResetEmail.Location = new Point(0, 22);
            txtResetEmail.Margin = new Padding(0);
            txtResetEmail.MaxLength = 32767;
            txtResetEmail.MinimumSize = new Size(60, 50);
            txtResetEmail.Name = "txtResetEmail";
            txtResetEmail.PlaceholderText = "you@example.com";
            txtResetEmail.Size = new Size(404, 50);
            txtResetEmail.TabIndex = 6;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Dock = DockStyle.Fill;
            errorProvider.SetIconPadding(txtNewPassword, -32);
            txtNewPassword.IsPassword = true;
            txtNewPassword.Location = new Point(0, 22);
            txtNewPassword.Margin = new Padding(0);
            txtNewPassword.MaxLength = 32767;
            txtNewPassword.MinimumSize = new Size(60, 50);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PlaceholderText = "Your new password";
            txtNewPassword.Size = new Size(404, 50);
            txtNewPassword.TabIndex = 9;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Dock = DockStyle.Fill;
            errorProvider.SetIconPadding(txtConfirmPassword, -32);
            txtConfirmPassword.IsPassword = true;
            txtConfirmPassword.Location = new Point(0, 22);
            txtConfirmPassword.Margin = new Padding(0);
            txtConfirmPassword.MaxLength = 32767;
            txtConfirmPassword.MinimumSize = new Size(60, 50);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "Repeat the password";
            txtConfirmPassword.Size = new Size(404, 50);
            txtConfirmPassword.TabIndex = 12;
            // 
            // tblRoot
            // 
            tblRoot.BackColor = Color.White;
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(pnlResetTopDivider, 0, 1);
            tblRoot.Controls.Add(pnlResetEmail, 0, 2);
            tblRoot.Controls.Add(pnlResetNew, 0, 3);
            tblRoot.Controls.Add(pnlResetConfirm, 0, 4);
            tblRoot.Controls.Add(pnlResetSpacer, 0, 5);
            tblRoot.Controls.Add(pnlResetBottomDivider, 0, 6);
            tblRoot.Controls.Add(flowDialogButtons, 0, 7);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.Padding = new Padding(32, 26, 32, 20);
            tblRoot.RowCount = 8;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Size = new Size(468, 458);
            tblRoot.TabIndex = 0;
            // 
            // flowDialogHeader
            // 
            flowDialogHeader.BackColor = Color.Transparent;
            flowDialogHeader.Controls.Add(lblResetTitle);
            flowDialogHeader.Controls.Add(lblResetSub);
            flowDialogHeader.Dock = DockStyle.Fill;
            flowDialogHeader.FlowDirection = FlowDirection.TopDown;
            flowDialogHeader.Location = new Point(32, 26);
            flowDialogHeader.Margin = new Padding(0);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.Size = new Size(404, 72);
            flowDialogHeader.TabIndex = 1;
            flowDialogHeader.WrapContents = false;
            // 
            // lblResetTitle
            // 
            lblResetTitle.AutoSize = true;
            lblResetTitle.BackColor = Color.Transparent;
            lblResetTitle.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblResetTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblResetTitle.Location = new Point(0, 0);
            lblResetTitle.Margin = new Padding(0, 0, 0, 2);
            lblResetTitle.Name = "lblResetTitle";
            lblResetTitle.Size = new Size(215, 36);
            lblResetTitle.TabIndex = 2;
            lblResetTitle.Text = "Reset password";
            // 
            // lblResetSub
            // 
            lblResetSub.AutoSize = true;
            lblResetSub.BackColor = Color.Transparent;
            lblResetSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblResetSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblResetSub.Location = new Point(0, 38);
            lblResetSub.Margin = new Padding(0);
            lblResetSub.Name = "lblResetSub";
            lblResetSub.Size = new Size(288, 19);
            lblResetSub.TabIndex = 3;
            lblResetSub.Text = "Enter your email and choose a new password.";
            // 
            // pnlResetTopDivider
            // 
            pnlResetTopDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlResetTopDivider.Dock = DockStyle.Fill;
            pnlResetTopDivider.Location = new Point(32, 98);
            pnlResetTopDivider.Margin = new Padding(0);
            pnlResetTopDivider.Name = "pnlResetTopDivider";
            pnlResetTopDivider.Size = new Size(404, 1);
            pnlResetTopDivider.TabIndex = 4;
            // 
            // pnlResetEmail
            // 
            pnlResetEmail.BackColor = Color.Transparent;
            pnlResetEmail.Controls.Add(txtResetEmail);
            pnlResetEmail.Controls.Add(lblResetEmailCaption);
            pnlResetEmail.Dock = DockStyle.Fill;
            pnlResetEmail.Location = new Point(32, 99);
            pnlResetEmail.Margin = new Padding(0, 0, 0, 8);
            pnlResetEmail.Name = "pnlResetEmail";
            pnlResetEmail.Size = new Size(404, 70);
            pnlResetEmail.TabIndex = 5;
            // 
            // lblResetEmailCaption
            // 
            lblResetEmailCaption.BackColor = Color.Transparent;
            lblResetEmailCaption.Dock = DockStyle.Top;
            lblResetEmailCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblResetEmailCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblResetEmailCaption.Location = new Point(0, 0);
            lblResetEmailCaption.Name = "lblResetEmailCaption";
            lblResetEmailCaption.Size = new Size(404, 22);
            lblResetEmailCaption.TabIndex = 7;
            lblResetEmailCaption.Text = "Email";
            lblResetEmailCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlResetNew
            // 
            pnlResetNew.BackColor = Color.Transparent;
            pnlResetNew.Controls.Add(txtNewPassword);
            pnlResetNew.Controls.Add(lblNewPasswordCaption);
            pnlResetNew.Dock = DockStyle.Fill;
            pnlResetNew.Location = new Point(32, 177);
            pnlResetNew.Margin = new Padding(0, 0, 0, 8);
            pnlResetNew.Name = "pnlResetNew";
            pnlResetNew.Size = new Size(404, 70);
            pnlResetNew.TabIndex = 8;
            // 
            // lblNewPasswordCaption
            // 
            lblNewPasswordCaption.BackColor = Color.Transparent;
            lblNewPasswordCaption.Dock = DockStyle.Top;
            lblNewPasswordCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblNewPasswordCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblNewPasswordCaption.Location = new Point(0, 0);
            lblNewPasswordCaption.Name = "lblNewPasswordCaption";
            lblNewPasswordCaption.Size = new Size(404, 22);
            lblNewPasswordCaption.TabIndex = 10;
            lblNewPasswordCaption.Text = "New password";
            lblNewPasswordCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlResetConfirm
            // 
            pnlResetConfirm.BackColor = Color.Transparent;
            pnlResetConfirm.Controls.Add(txtConfirmPassword);
            pnlResetConfirm.Controls.Add(lblConfirmPasswordCaption);
            pnlResetConfirm.Dock = DockStyle.Fill;
            pnlResetConfirm.Location = new Point(32, 255);
            pnlResetConfirm.Margin = new Padding(0, 0, 0, 8);
            pnlResetConfirm.Name = "pnlResetConfirm";
            pnlResetConfirm.Size = new Size(404, 70);
            pnlResetConfirm.TabIndex = 11;
            // 
            // lblConfirmPasswordCaption
            // 
            lblConfirmPasswordCaption.BackColor = Color.Transparent;
            lblConfirmPasswordCaption.Dock = DockStyle.Top;
            lblConfirmPasswordCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblConfirmPasswordCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblConfirmPasswordCaption.Location = new Point(0, 0);
            lblConfirmPasswordCaption.Name = "lblConfirmPasswordCaption";
            lblConfirmPasswordCaption.Size = new Size(404, 22);
            lblConfirmPasswordCaption.TabIndex = 13;
            lblConfirmPasswordCaption.Text = "Confirm password";
            lblConfirmPasswordCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlResetSpacer
            // 
            pnlResetSpacer.BackColor = Color.Transparent;
            pnlResetSpacer.Dock = DockStyle.Fill;
            pnlResetSpacer.Location = new Point(32, 333);
            pnlResetSpacer.Margin = new Padding(0);
            pnlResetSpacer.Name = "pnlResetSpacer";
            pnlResetSpacer.Size = new Size(404, 48);
            pnlResetSpacer.TabIndex = 14;
            // 
            // pnlResetBottomDivider
            // 
            pnlResetBottomDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlResetBottomDivider.Dock = DockStyle.Fill;
            pnlResetBottomDivider.Location = new Point(32, 381);
            pnlResetBottomDivider.Margin = new Padding(0);
            pnlResetBottomDivider.Name = "pnlResetBottomDivider";
            pnlResetBottomDivider.Size = new Size(404, 1);
            pnlResetBottomDivider.TabIndex = 15;
            // 
            // flowDialogButtons
            // 
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.Controls.Add(btnResetConfirm);
            flowDialogButtons.Controls.Add(btnResetCancel);
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Location = new Point(32, 382);
            flowDialogButtons.Margin = new Padding(0);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.Size = new Size(404, 56);
            flowDialogButtons.TabIndex = 16;
            flowDialogButtons.WrapContents = false;
            // 
            // btnResetConfirm
            // 
            btnResetConfirm.FlatStyle = FlatStyle.Flat;
            btnResetConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnResetConfirm.Location = new Point(244, 10);
            btnResetConfirm.Margin = new Padding(8, 10, 0, 0);
            btnResetConfirm.Name = "btnResetConfirm";
            btnResetConfirm.Size = new Size(160, 44);
            btnResetConfirm.TabIndex = 17;
            btnResetConfirm.Text = "Reset password";
            // 
            // btnResetCancel
            // 
            btnResetCancel.FlatStyle = FlatStyle.Flat;
            btnResetCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnResetCancel.Location = new Point(126, 10);
            btnResetCancel.Margin = new Padding(8, 10, 0, 0);
            btnResetCancel.Name = "btnResetCancel";
            btnResetCancel.Size = new Size(110, 44);
            btnResetCancel.TabIndex = 18;
            btnResetCancel.Text = "Cancel";
            btnResetCancel.Variant = ButtonVariant.Ghost;
            // 
            // ResetPasswordDialog
            // 
            AcceptButton = btnResetConfirm;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnResetCancel;
            ClientSize = new Size(468, 458);
            Controls.Add(tblRoot);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResetPasswordDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reset your password";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            flowDialogHeader.PerformLayout();
            pnlResetEmail.ResumeLayout(false);
            pnlResetNew.ResumeLayout(false);
            pnlResetConfirm.ResumeLayout(false);
            flowDialogButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblRoot;
        private FlowLayoutPanel flowDialogHeader;
        private Label lblResetTitle;
        private Label lblResetSub;
        private Panel pnlResetTopDivider;
        private Panel pnlResetEmail;
        private RoundedInput txtResetEmail;
        private Label lblResetEmailCaption;
        private Panel pnlResetNew;
        private RoundedInput txtNewPassword;
        private Label lblNewPasswordCaption;
        private Panel pnlResetConfirm;
        private RoundedInput txtConfirmPassword;
        private Label lblConfirmPasswordCaption;
        private Panel pnlResetSpacer;
        private Panel pnlResetBottomDivider;
        private FlowLayoutPanel flowDialogButtons;
        private ModernButton btnResetConfirm;
        private ModernButton btnResetCancel;
        private ErrorProvider errorProvider;
    }
}
