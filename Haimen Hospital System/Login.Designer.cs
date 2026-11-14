namespace Haimen_Hospital_System
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            gradBrand = new GradientPanel();
            lblRoles = new Label();
            lblBrandDesc = new Label();
            lblWelCaption = new Label();
            lblHaiCaption = new Label();
            logoMark = new LogoMark();
            pnlForm = new Panel();
            tblSignup = new TableLayoutPanel();
            lblNoAccountCaption = new Label();
            lnklblSign = new LinkLabel();
            btnlogin = new ModernButton();
            lnklblforgot = new LinkLabel();
            txtpasslog = new RoundedInput();
            lblPassCaption = new Label();
            txtemaillog = new RoundedInput();
            lblMailCaption = new Label();
            lblSignInSub = new Label();
            lblSignIn = new Label();
            gradBrand.SuspendLayout();
            pnlForm.SuspendLayout();
            tblSignup.SuspendLayout();
            SuspendLayout();
            //
            // gradBrand
            //
            gradBrand.Controls.Add(lblRoles);
            gradBrand.Controls.Add(lblBrandDesc);
            gradBrand.Controls.Add(lblWelCaption);
            gradBrand.Controls.Add(lblHaiCaption);
            gradBrand.Controls.Add(logoMark);
            gradBrand.Dock = DockStyle.Left;
            gradBrand.Location = new Point(0, 0);
            gradBrand.Name = "gradBrand";
            gradBrand.Size = new Size(400, 599);
            gradBrand.TabIndex = 6;
            //
            // lblRoles
            //
            lblRoles.BackColor = Color.Transparent;
            lblRoles.Font = new Font("Segoe UI Variable Text", 9F);
            lblRoles.ForeColor = Color.FromArgb(253, 232, 224);
            lblRoles.Location = new Point(46, 520);
            lblRoles.Name = "lblRoles";
            lblRoles.Size = new Size(310, 20);
            lblRoles.TabIndex = 4;
            lblRoles.Text = "Patients  ·  Doctors  ·  Receptionists  ·  Admins";
            //
            // lblBrandDesc
            //
            lblBrandDesc.BackColor = Color.Transparent;
            lblBrandDesc.Font = new Font("Segoe UI Variable Text", 11.25F);
            lblBrandDesc.ForeColor = Color.FromArgb(253, 236, 229);
            lblBrandDesc.Location = new Point(46, 330);
            lblBrandDesc.Name = "lblBrandDesc";
            lblBrandDesc.Size = new Size(300, 72);
            lblBrandDesc.TabIndex = 3;
            lblBrandDesc.Text = "Book appointments, check doctor timings and read your medical records in one place.";
            //
            // lblWelCaption
            //
            lblWelCaption.BackColor = Color.Transparent;
            lblWelCaption.Font = new Font("Segoe UI Variable Display", 27F, FontStyle.Bold);
            lblWelCaption.ForeColor = Color.White;
            lblWelCaption.Location = new Point(42, 212);
            lblWelCaption.Name = "lblWelCaption";
            lblWelCaption.Size = new Size(330, 106);
            lblWelCaption.TabIndex = 2;
            lblWelCaption.Text = "Welcome to\r\nHaimen Hospital";
            //
            // lblHaiCaption
            //
            lblHaiCaption.BackColor = Color.Transparent;
            lblHaiCaption.Font = new Font("Segoe UI Variable Display", 12.75F, FontStyle.Bold);
            lblHaiCaption.ForeColor = Color.White;
            lblHaiCaption.Location = new Point(96, 52);
            lblHaiCaption.Name = "lblHaiCaption";
            lblHaiCaption.Size = new Size(220, 28);
            lblHaiCaption.TabIndex = 1;
            lblHaiCaption.Text = "Haimen Hospital";
            lblHaiCaption.TextAlign = ContentAlignment.MiddleLeft;
            //
            // logoMark
            //
            logoMark.BackColor = Color.Transparent;
            logoMark.Location = new Point(46, 46);
            logoMark.Name = "logoMark";
            logoMark.Size = new Size(40, 40);
            logoMark.TabIndex = 0;
            logoMark.TabStop = false;
            //
            // pnlForm
            //
            pnlForm.BackColor = Color.White;
            pnlForm.Controls.Add(tblSignup);
            pnlForm.Controls.Add(btnlogin);
            pnlForm.Controls.Add(lnklblforgot);
            pnlForm.Controls.Add(txtpasslog);
            pnlForm.Controls.Add(lblPassCaption);
            pnlForm.Controls.Add(txtemaillog);
            pnlForm.Controls.Add(lblMailCaption);
            pnlForm.Controls.Add(lblSignInSub);
            pnlForm.Controls.Add(lblSignIn);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(400, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(516, 599);
            pnlForm.TabIndex = 0;
            //
            // tblSignup
            //
            tblSignup.ColumnCount = 4;
            tblSignup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSignup.ColumnStyles.Add(new ColumnStyle());
            tblSignup.ColumnStyles.Add(new ColumnStyle());
            tblSignup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblSignup.Controls.Add(lblNoAccountCaption, 1, 0);
            tblSignup.Controls.Add(lnklblSign, 2, 0);
            tblSignup.Location = new Point(88, 462);
            tblSignup.Margin = new Padding(0);
            tblSignup.Name = "tblSignup";
            tblSignup.RowCount = 1;
            tblSignup.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSignup.Size = new Size(340, 26);
            tblSignup.TabIndex = 5;
            //
            // lblNoAccountCaption
            //
            lblNoAccountCaption.Anchor = AnchorStyles.None;
            lblNoAccountCaption.AutoSize = true;
            lblNoAccountCaption.Font = new Font("Segoe UI Variable Text", 10F);
            lblNoAccountCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblNoAccountCaption.Location = new Point(105, 4);
            lblNoAccountCaption.Margin = new Padding(0, 0, 4, 0);
            lblNoAccountCaption.Name = "lblNoAccountCaption";
            lblNoAccountCaption.Size = new Size(77, 18);
            lblNoAccountCaption.TabIndex = 0;
            lblNoAccountCaption.Text = "No account?";
            //
            // lnklblSign
            //
            lnklblSign.Anchor = AnchorStyles.None;
            lnklblSign.AutoSize = true;
            lnklblSign.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Bold);
            lnklblSign.Location = new Point(186, 4);
            lnklblSign.Margin = new Padding(0);
            lnklblSign.Name = "lnklblSign";
            lnklblSign.Size = new Size(50, 18);
            lnklblSign.TabIndex = 1;
            lnklblSign.TabStop = true;
            lnklblSign.Text = "Sign up";
            //
            // btnlogin
            //
            btnlogin.Font = new Font("Segoe UI Variable Text", 11F, FontStyle.Bold);
            btnlogin.Location = new Point(88, 396);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(340, 48);
            btnlogin.TabIndex = 3;
            btnlogin.Text = "Login";
            //
            // lnklblforgot
            //
            lnklblforgot.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnklblforgot.AutoSize = true;
            lnklblforgot.Font = new Font("Segoe UI Variable Text", 9.75F, FontStyle.Bold);
            lnklblforgot.Location = new Point(276, 358);
            lnklblforgot.Name = "lnklblforgot";
            lnklblforgot.Size = new Size(152, 17);
            lnklblforgot.TabIndex = 2;
            lnklblforgot.TabStop = true;
            lnklblforgot.Text = "Forgot your password?";
            //
            // txtpasslog
            //
            txtpasslog.IsPassword = true;
            txtpasslog.Location = new Point(84, 296);
            txtpasslog.Name = "txtpasslog";
            txtpasslog.Size = new Size(348, 52);
            txtpasslog.TabIndex = 1;
            //
            // lblPassCaption
            //
            lblPassCaption.AutoSize = true;
            lblPassCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblPassCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblPassCaption.Location = new Point(88, 278);
            lblPassCaption.Name = "lblPassCaption";
            lblPassCaption.Size = new Size(61, 16);
            lblPassCaption.TabIndex = 7;
            lblPassCaption.Text = "Password";
            //
            // txtemaillog
            //
            txtemaillog.Location = new Point(84, 220);
            txtemaillog.Name = "txtemaillog";
            txtemaillog.Size = new Size(348, 52);
            txtemaillog.TabIndex = 0;
            //
            // lblMailCaption
            //
            lblMailCaption.AutoSize = true;
            lblMailCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblMailCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblMailCaption.Location = new Point(88, 202);
            lblMailCaption.Name = "lblMailCaption";
            lblMailCaption.Size = new Size(36, 16);
            lblMailCaption.TabIndex = 6;
            lblMailCaption.Text = "Email";
            //
            // lblSignInSub
            //
            lblSignInSub.AutoSize = true;
            lblSignInSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblSignInSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblSignInSub.Location = new Point(88, 150);
            lblSignInSub.Name = "lblSignInSub";
            lblSignInSub.Size = new Size(223, 19);
            lblSignInSub.TabIndex = 5;
            lblSignInSub.Text = "Use the email you registered with.";
            //
            // lblSignIn
            //
            lblSignIn.AutoSize = true;
            lblSignIn.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblSignIn.ForeColor = Color.FromArgb(43, 45, 66);
            lblSignIn.Location = new Point(84, 104);
            lblSignIn.Name = "lblSignIn";
            lblSignIn.Size = new Size(104, 37);
            lblSignIn.TabIndex = 4;
            lblSignIn.Text = "Sign in";
            //
            // Login
            //
            AcceptButton = btnlogin;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(916, 599);
            Controls.Add(pnlForm);
            Controls.Add(gradBrand);
            Font = new Font("Segoe UI Variable Text", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Haimen Hospital";
            gradBrand.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            tblSignup.ResumeLayout(false);
            tblSignup.PerformLayout();
            ResumeLayout(false);
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtemaillog, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtemaillog, -32);
            errorProvider.SetIconAlignment(txtpasslog, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtpasslog, -32);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private GradientPanel gradBrand;
        private Label lblRoles;
        private Label lblBrandDesc;
        private Label lblWelCaption;
        private Label lblHaiCaption;
        private LogoMark logoMark;
        private Panel pnlForm;
        private TableLayoutPanel tblSignup;
        private Label lblNoAccountCaption;
        private LinkLabel lnklblSign;
        private ModernButton btnlogin;
        private LinkLabel lnklblforgot;
        private RoundedInput txtpasslog;
        private Label lblPassCaption;
        private RoundedInput txtemaillog;
        private Label lblMailCaption;
        private Label lblSignInSub;
        private Label lblSignIn;
        private ErrorProvider errorProvider;
    }
}
