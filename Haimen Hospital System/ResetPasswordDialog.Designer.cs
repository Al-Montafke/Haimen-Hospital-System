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
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tblRoot = new TableLayoutPanel();
            flowDialogHeader = new FlowLayoutPanel();
            lblResetTitle = new Label();
            lblResetSub = new Label();
            pnlResetTopDivider = new Panel();
            pnlResetEmail = new Panel();
            txtResetEmail = new RoundedInput();
            lblResetEmailCaption = new Label();
            pnlResetNew = new Panel();
            txtNewPassword = new RoundedInput();
            lblNewPasswordCaption = new Label();
            pnlResetConfirm = new Panel();
            txtConfirmPassword = new RoundedInput();
            lblConfirmPasswordCaption = new Label();
            pnlResetSpacer = new Panel();
            pnlResetBottomDivider = new Panel();
            flowDialogButtons = new FlowLayoutPanel();
            btnResetConfirm = new ModernButton();
            btnResetCancel = new ModernButton();
            tblRoot.SuspendLayout();
            flowDialogHeader.SuspendLayout();
            pnlResetEmail.SuspendLayout();
            pnlResetNew.SuspendLayout();
            pnlResetConfirm.SuspendLayout();
            flowDialogButtons.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.BackColor = Color.White;
            tblRoot.Margin = new Padding(0, 0, 0, 0);
            tblRoot.Padding = new Padding(32, 26, 32, 20);
            tblRoot.ColumnCount = 1;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRoot.RowCount = 8;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblRoot.Controls.Add(flowDialogHeader, 0, 0);
            tblRoot.Controls.Add(pnlResetTopDivider, 0, 1);
            tblRoot.Controls.Add(pnlResetEmail, 0, 2);
            tblRoot.Controls.Add(pnlResetNew, 0, 3);
            tblRoot.Controls.Add(pnlResetConfirm, 0, 4);
            tblRoot.Controls.Add(pnlResetSpacer, 0, 5);
            tblRoot.Controls.Add(pnlResetBottomDivider, 0, 6);
            tblRoot.Controls.Add(flowDialogButtons, 0, 7);
            tblRoot.Name = "tblRoot";
            tblRoot.TabIndex = 0;
            //
            // flowDialogHeader
            //
            flowDialogHeader.Dock = DockStyle.Fill;
            flowDialogHeader.BackColor = Color.Transparent;
            flowDialogHeader.FlowDirection = FlowDirection.TopDown;
            flowDialogHeader.Margin = new Padding(0, 0, 0, 0);
            flowDialogHeader.WrapContents = false;
            flowDialogHeader.Controls.Add(lblResetTitle);
            flowDialogHeader.Controls.Add(lblResetSub);
            flowDialogHeader.Name = "flowDialogHeader";
            flowDialogHeader.TabIndex = 1;
            //
            // lblResetTitle
            //
            lblResetTitle.AutoSize = true;
            lblResetTitle.BackColor = Color.Transparent;
            lblResetTitle.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblResetTitle.ForeColor = Color.FromArgb(43, 45, 66);
            lblResetTitle.Margin = new Padding(-3, 0, 0, 2);
            lblResetTitle.Text = "Reset password";
            lblResetTitle.Name = "lblResetTitle";
            lblResetTitle.TabIndex = 2;
            //
            // lblResetSub
            //
            lblResetSub.AutoSize = true;
            lblResetSub.BackColor = Color.Transparent;
            lblResetSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblResetSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblResetSub.Margin = new Padding(0, 0, 0, 0);
            lblResetSub.Text = "Enter your email and choose a new password.";
            lblResetSub.Name = "lblResetSub";
            lblResetSub.TabIndex = 3;
            //
            // pnlResetTopDivider
            //
            pnlResetTopDivider.Dock = DockStyle.Fill;
            pnlResetTopDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlResetTopDivider.Margin = new Padding(0, 0, 0, 0);
            pnlResetTopDivider.Size = new Size(100, 1);
            pnlResetTopDivider.Name = "pnlResetTopDivider";
            pnlResetTopDivider.TabIndex = 4;
            //
            // pnlResetEmail
            //
            pnlResetEmail.Dock = DockStyle.Fill;
            pnlResetEmail.BackColor = Color.Transparent;
            pnlResetEmail.Margin = new Padding(0, 0, 0, 8);
            pnlResetEmail.Controls.Add(txtResetEmail);
            pnlResetEmail.Controls.Add(lblResetEmailCaption);
            pnlResetEmail.Name = "pnlResetEmail";
            pnlResetEmail.TabIndex = 5;
            //
            // txtResetEmail
            //
            txtResetEmail.Margin = new Padding(0, 0, 0, 0);
            txtResetEmail.MinimumSize = new Size(60, 50);
            txtResetEmail.PlaceholderText = "you@example.com";
            txtResetEmail.Size = new Size(240, 50);
            txtResetEmail.Dock = DockStyle.Fill;
            txtResetEmail.Name = "txtResetEmail";
            txtResetEmail.TabIndex = 6;
            //
            // lblResetEmailCaption
            //
            lblResetEmailCaption.Dock = DockStyle.Top;
            lblResetEmailCaption.BackColor = Color.Transparent;
            lblResetEmailCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblResetEmailCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblResetEmailCaption.Size = new Size(100, 22);
            lblResetEmailCaption.TextAlign = ContentAlignment.BottomLeft;
            lblResetEmailCaption.Text = "Email";
            lblResetEmailCaption.Name = "lblResetEmailCaption";
            lblResetEmailCaption.TabIndex = 7;
            //
            // pnlResetNew
            //
            pnlResetNew.Dock = DockStyle.Fill;
            pnlResetNew.BackColor = Color.Transparent;
            pnlResetNew.Margin = new Padding(0, 0, 0, 8);
            pnlResetNew.Controls.Add(txtNewPassword);
            pnlResetNew.Controls.Add(lblNewPasswordCaption);
            pnlResetNew.Name = "pnlResetNew";
            pnlResetNew.TabIndex = 8;
            //
            // txtNewPassword
            //
            txtNewPassword.IsPassword = true;
            txtNewPassword.Margin = new Padding(0, 0, 0, 0);
            txtNewPassword.MinimumSize = new Size(60, 50);
            txtNewPassword.PlaceholderText = "Your new password";
            txtNewPassword.Size = new Size(240, 50);
            txtNewPassword.Dock = DockStyle.Fill;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.TabIndex = 9;
            //
            // lblNewPasswordCaption
            //
            lblNewPasswordCaption.Dock = DockStyle.Top;
            lblNewPasswordCaption.BackColor = Color.Transparent;
            lblNewPasswordCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblNewPasswordCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblNewPasswordCaption.Size = new Size(100, 22);
            lblNewPasswordCaption.TextAlign = ContentAlignment.BottomLeft;
            lblNewPasswordCaption.Text = "New password";
            lblNewPasswordCaption.Name = "lblNewPasswordCaption";
            lblNewPasswordCaption.TabIndex = 10;
            //
            // pnlResetConfirm
            //
            pnlResetConfirm.Dock = DockStyle.Fill;
            pnlResetConfirm.BackColor = Color.Transparent;
            pnlResetConfirm.Margin = new Padding(0, 0, 0, 8);
            pnlResetConfirm.Controls.Add(txtConfirmPassword);
            pnlResetConfirm.Controls.Add(lblConfirmPasswordCaption);
            pnlResetConfirm.Name = "pnlResetConfirm";
            pnlResetConfirm.TabIndex = 11;
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.IsPassword = true;
            txtConfirmPassword.Margin = new Padding(0, 0, 0, 0);
            txtConfirmPassword.MinimumSize = new Size(60, 50);
            txtConfirmPassword.PlaceholderText = "Repeat the password";
            txtConfirmPassword.Size = new Size(240, 50);
            txtConfirmPassword.Dock = DockStyle.Fill;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.TabIndex = 12;
            //
            // lblConfirmPasswordCaption
            //
            lblConfirmPasswordCaption.Dock = DockStyle.Top;
            lblConfirmPasswordCaption.BackColor = Color.Transparent;
            lblConfirmPasswordCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblConfirmPasswordCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblConfirmPasswordCaption.Size = new Size(100, 22);
            lblConfirmPasswordCaption.TextAlign = ContentAlignment.BottomLeft;
            lblConfirmPasswordCaption.Text = "Confirm password";
            lblConfirmPasswordCaption.Name = "lblConfirmPasswordCaption";
            lblConfirmPasswordCaption.TabIndex = 13;
            //
            // pnlResetSpacer
            //
            pnlResetSpacer.Dock = DockStyle.Fill;
            pnlResetSpacer.BackColor = Color.Transparent;
            pnlResetSpacer.Margin = new Padding(0, 0, 0, 0);
            pnlResetSpacer.Name = "pnlResetSpacer";
            pnlResetSpacer.TabIndex = 14;
            //
            // pnlResetBottomDivider
            //
            pnlResetBottomDivider.Dock = DockStyle.Fill;
            pnlResetBottomDivider.BackColor = Color.FromArgb(236, 229, 220);
            pnlResetBottomDivider.Margin = new Padding(0, 0, 0, 0);
            pnlResetBottomDivider.Size = new Size(100, 1);
            pnlResetBottomDivider.Name = "pnlResetBottomDivider";
            pnlResetBottomDivider.TabIndex = 15;
            //
            // flowDialogButtons
            //
            flowDialogButtons.Dock = DockStyle.Fill;
            flowDialogButtons.BackColor = Color.Transparent;
            flowDialogButtons.FlowDirection = FlowDirection.RightToLeft;
            flowDialogButtons.Margin = new Padding(0, 0, 0, 0);
            flowDialogButtons.WrapContents = false;
            flowDialogButtons.Controls.Add(btnResetConfirm);
            flowDialogButtons.Controls.Add(btnResetCancel);
            flowDialogButtons.Name = "flowDialogButtons";
            flowDialogButtons.TabIndex = 16;
            //
            // btnResetConfirm
            //
            btnResetConfirm.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnResetConfirm.Size = new Size(160, 44);
            btnResetConfirm.Text = "Reset password";
            btnResetConfirm.Margin = new Padding(8, 10, 0, 0);
            btnResetConfirm.Name = "btnResetConfirm";
            btnResetConfirm.TabIndex = 17;
            //
            // btnResetCancel
            //
            btnResetCancel.Font = new Font("Segoe UI Variable Text", 10.5F, FontStyle.Bold);
            btnResetCancel.Size = new Size(110, 44);
            btnResetCancel.Text = "Cancel";
            btnResetCancel.Variant = ButtonVariant.Ghost;
            btnResetCancel.Margin = new Padding(8, 10, 0, 0);
            btnResetCancel.Name = "btnResetCancel";
            btnResetCancel.TabIndex = 18;
            //
            // ResetPasswordDialog
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            AcceptButton = btnResetConfirm;
            CancelButton = btnResetCancel;
            ClientSize = new Size(468, 458);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reset your password";
            Controls.Add(tblRoot);
            Name = "ResetPasswordDialog";
            tblRoot.ResumeLayout(false);
            flowDialogHeader.ResumeLayout(false);
            pnlResetEmail.ResumeLayout(false);
            pnlResetNew.ResumeLayout(false);
            pnlResetConfirm.ResumeLayout(false);
            flowDialogButtons.ResumeLayout(false);
            tblRoot.PerformLayout();
            flowDialogHeader.PerformLayout();
            pnlResetEmail.PerformLayout();
            pnlResetNew.PerformLayout();
            pnlResetConfirm.PerformLayout();
            flowDialogButtons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtResetEmail, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtResetEmail, -32);
            errorProvider.SetIconAlignment(txtNewPassword, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtNewPassword, -32);
            errorProvider.SetIconAlignment(txtConfirmPassword, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtConfirmPassword, -32);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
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
