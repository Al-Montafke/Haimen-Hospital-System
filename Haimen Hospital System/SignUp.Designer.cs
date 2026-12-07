namespace Haimen_Hospital_System
{
    partial class SignUp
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
            gradBrand = new GradientPanel();
            lblRoles = new Label();
            lblBrandDesc = new Label();
            lblWelCaption = new Label();
            lblHaimenCaption = new Label();
            logoMark = new LogoMark();
            pnlForm = new Panel();
            tblLogin = new TableLayoutPanel();
            lblGotAccCaption = new Label();
            lnklbllogin = new LinkLabel();
            btnsignup = new ModernButton();
            txtpass = new RoundedInput();
            lblPasswordCaption = new Label();
            txtname = new RoundedInput();
            lblname = new Label();
            txtnId = new RoundedInput();
            lblnId = new Label();
            txtemail = new RoundedInput();
            lblEmailCap = new Label();
            lblSignUpSub = new Label();
            lblSignUp = new Label();
            gradBrand.SuspendLayout();
            pnlForm.SuspendLayout();
            tblLogin.SuspendLayout();
            SuspendLayout();
            //
            // gradBrand
            //
            gradBrand.Controls.Add(lblRoles);
            gradBrand.Controls.Add(lblBrandDesc);
            gradBrand.Controls.Add(lblWelCaption);
            gradBrand.Controls.Add(lblHaimenCaption);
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
            lblBrandDesc.Text = "Create your account to book appointments and read your medical records in one place.";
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
            // lblHaimenCaption
            //
            lblHaimenCaption.BackColor = Color.Transparent;
            lblHaimenCaption.Font = new Font("Segoe UI Variable Display", 12.75F, FontStyle.Bold);
            lblHaimenCaption.ForeColor = Color.White;
            lblHaimenCaption.Location = new Point(96, 52);
            lblHaimenCaption.Name = "lblHaimenCaption";
            lblHaimenCaption.Size = new Size(220, 28);
            lblHaimenCaption.TabIndex = 1;
            lblHaimenCaption.Text = "Haimen Hospital";
            lblHaimenCaption.TextAlign = ContentAlignment.MiddleLeft;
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
            pnlForm.Controls.Add(tblLogin);
            pnlForm.Controls.Add(btnsignup);
            pnlForm.Controls.Add(txtpass);
            pnlForm.Controls.Add(lblPasswordCaption);
            pnlForm.Controls.Add(txtname);
            pnlForm.Controls.Add(lblname);
            pnlForm.Controls.Add(txtnId);
            pnlForm.Controls.Add(lblnId);
            pnlForm.Controls.Add(txtemail);
            pnlForm.Controls.Add(lblEmailCap);
            pnlForm.Controls.Add(lblSignUpSub);
            pnlForm.Controls.Add(lblSignUp);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(400, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(516, 599);
            pnlForm.TabIndex = 0;
            //
            // tblLogin
            //
            tblLogin.ColumnCount = 4;
            tblLogin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLogin.ColumnStyles.Add(new ColumnStyle());
            tblLogin.ColumnStyles.Add(new ColumnStyle());
            tblLogin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLogin.Controls.Add(lblGotAccCaption, 1, 0);
            tblLogin.Controls.Add(lnklbllogin, 2, 0);
            tblLogin.Location = new Point(88, 524);
            tblLogin.Margin = new Padding(0);
            tblLogin.Name = "tblLogin";
            tblLogin.RowCount = 1;
            tblLogin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLogin.Size = new Size(340, 26);
            tblLogin.TabIndex = 5;
            //
            // lblGotAccCaption
            //
            lblGotAccCaption.Anchor = AnchorStyles.None;
            lblGotAccCaption.AutoSize = true;
            lblGotAccCaption.Font = new Font("Segoe UI Variable Text", 10F);
            lblGotAccCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblGotAccCaption.Location = new Point(100, 4);
            lblGotAccCaption.Margin = new Padding(0, 0, 4, 0);
            lblGotAccCaption.Name = "lblGotAccCaption";
            lblGotAccCaption.Size = new Size(102, 18);
            lblGotAccCaption.TabIndex = 0;
            lblGotAccCaption.Text = "Got an account?";
            //
            // lnklbllogin
            //
            lnklbllogin.Anchor = AnchorStyles.None;
            lnklbllogin.AutoSize = true;
            lnklbllogin.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Bold);
            lnklbllogin.Location = new Point(206, 4);
            lnklbllogin.Margin = new Padding(0);
            lnklbllogin.Name = "lnklbllogin";
            lnklbllogin.Size = new Size(36, 18);
            lnklbllogin.TabIndex = 1;
            lnklbllogin.TabStop = true;
            lnklbllogin.Text = "Login";
            //
            // btnsignup
            //
            btnsignup.Font = new Font("Segoe UI Variable Text", 11F, FontStyle.Bold);
            btnsignup.Location = new Point(88, 462);
            btnsignup.Name = "btnsignup";
            btnsignup.Size = new Size(340, 48);
            btnsignup.TabIndex = 4;
            btnsignup.Text = "Sign up";
            //
            // txtpass
            //
            txtpass.IsPassword = true;
            txtpass.Location = new Point(84, 392);
            txtpass.Name = "txtpass";
            txtpass.Size = new Size(348, 52);
            txtpass.TabIndex = 3;
            //
            // lblPasswordCaption
            //
            lblPasswordCaption.AutoSize = true;
            lblPasswordCaption.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblPasswordCaption.ForeColor = Color.FromArgb(102, 106, 126);
            lblPasswordCaption.Location = new Point(88, 374);
            lblPasswordCaption.Name = "lblPasswordCaption";
            lblPasswordCaption.Size = new Size(61, 16);
            lblPasswordCaption.TabIndex = 11;
            lblPasswordCaption.Text = "Password";
            //
            // txtname
            //
            txtname.Location = new Point(84, 316);
            txtname.Name = "txtname";
            txtname.Size = new Size(348, 52);
            txtname.TabIndex = 2;
            //
            // lblname
            //
            lblname.AutoSize = true;
            lblname.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblname.ForeColor = Color.FromArgb(102, 106, 126);
            lblname.Location = new Point(88, 298);
            lblname.Name = "lblname";
            lblname.Size = new Size(39, 16);
            lblname.TabIndex = 10;
            lblname.Text = "Name";
            //
            // txtnId
            //
            txtnId.Location = new Point(84, 240);
            txtnId.Name = "txtnId";
            txtnId.Size = new Size(348, 52);
            txtnId.TabIndex = 1;
            //
            // lblnId
            //
            lblnId.AutoSize = true;
            lblnId.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblnId.ForeColor = Color.FromArgb(102, 106, 126);
            lblnId.Location = new Point(88, 222);
            lblnId.Name = "lblnId";
            lblnId.Size = new Size(70, 16);
            lblnId.TabIndex = 9;
            lblnId.Text = "National-ID";
            //
            // txtemail
            //
            txtemail.Location = new Point(84, 164);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(348, 52);
            txtemail.TabIndex = 0;
            //
            // lblEmailCap
            //
            lblEmailCap.AutoSize = true;
            lblEmailCap.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Bold);
            lblEmailCap.ForeColor = Color.FromArgb(102, 106, 126);
            lblEmailCap.Location = new Point(88, 146);
            lblEmailCap.Name = "lblEmailCap";
            lblEmailCap.Size = new Size(36, 16);
            lblEmailCap.TabIndex = 8;
            lblEmailCap.Text = "Email";
            //
            // lblSignUpSub
            //
            lblSignUpSub.AutoSize = true;
            lblSignUpSub.Font = new Font("Segoe UI Variable Text", 10.5F);
            lblSignUpSub.ForeColor = Color.FromArgb(102, 106, 126);
            lblSignUpSub.Location = new Point(88, 100);
            lblSignUpSub.Name = "lblSignUpSub";
            lblSignUpSub.Size = new Size(240, 19);
            lblSignUpSub.TabIndex = 7;
            lblSignUpSub.Text = "Create your patient account in a minute.";
            //
            // lblSignUp
            //
            lblSignUp.AutoSize = true;
            lblSignUp.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            lblSignUp.ForeColor = Color.FromArgb(43, 45, 66);
            lblSignUp.Location = new Point(84, 52);
            lblSignUp.Name = "lblSignUp";
            lblSignUp.Size = new Size(110, 37);
            lblSignUp.TabIndex = 6;
            lblSignUp.Text = "Sign up";
            //
            // SignUp
            //
            AcceptButton = btnsignup;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(916, 599);
            Controls.Add(pnlForm);
            Controls.Add(gradBrand);
            Font = new Font("Segoe UI Variable Text", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SignUp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Haimen Hospital - Sign up";
            gradBrand.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            tblLogin.ResumeLayout(false);
            tblLogin.PerformLayout();
            ResumeLayout(false);
            //
            // errorProvider
            //
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            errorProvider.SetIconAlignment(txtemail, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtemail, -32);
            errorProvider.SetIconAlignment(txtnId, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtnId, -32);
            errorProvider.SetIconAlignment(txtname, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtname, -32);
            errorProvider.SetIconAlignment(txtpass, ErrorIconAlignment.MiddleRight);
            errorProvider.SetIconPadding(txtpass, -32);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        }

        #endregion

        private GradientPanel gradBrand;
        private Label lblRoles;
        private Label lblBrandDesc;
        private Label lblWelCaption;
        private Label lblHaimenCaption;
        private LogoMark logoMark;
        private Panel pnlForm;
        private TableLayoutPanel tblLogin;
        private Label lblGotAccCaption;
        private LinkLabel lnklbllogin;
        private ModernButton btnsignup;
        private RoundedInput txtpass;
        private Label lblPasswordCaption;
        private RoundedInput txtname;
        private Label lblname;
        private RoundedInput txtnId;
        private Label lblnId;
        private RoundedInput txtemail;
        private Label lblEmailCap;
        private Label lblSignUpSub;
        private Label lblSignUp;
        private ErrorProvider errorProvider;
    }
}
