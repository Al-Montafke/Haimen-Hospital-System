using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;

namespace Haimen_Hospital_System
{
    public partial class Login : Form
    {
        private readonly FormValidator _validator;
        private readonly AuthService _auth = new(new SqlUserRepository(), new JsonNationalRegistry());

        public Login()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Email(txtemaillog)
                .Require(txtpasslog, "Enter your password");
            btnlogin.Click += (_, _) =>
            {
                if (!_validator.Validate()) return;
                try
                {
                    User? user = _auth.Login(txtemaillog.Text, txtpasslog.Text);
                    if (user is null)
                    {
                        Toast.Show(this, "Email or password is incorrect", isError: true);
                        return;
                    }
                    OpenDashboard(user);
                }
                catch (SqlException)
                {
                    Toast.Show(this, "Can't reach the database. Is LocalDB running?", isError: true);
                }
            };

            // Icons and placeholder text (kept out of the designer file on purpose)
            txtemaillog.IconGlyph = Theme.Glyph.Mail;
            txtemaillog.PlaceholderText = "you@example.com";
            txtpasslog.IconGlyph = Theme.Glyph.Lock;
            txtpasslog.PlaceholderText = "Your password";

            // Motion: window fades in, the sign-in form rises into place one row after another
            Motion.FadeIn(this);
            Motion.Entrance(this, 14, 60, lblSignIn, lblSignInSub, lblMailCaption, txtemaillog,
                lblPassCaption, txtpasslog, lnklblforgot, btnlogin, tblSignup);

            // ---- UI navigation only (no sign-in logic yet). Remove or replace when real login exists. ----
            lnklblSign.LinkClicked += (_, _) => OpenSignUp();
            lnklblforgot.LinkClicked += (_, _) =>
            {
                using var dialog = new ResetPasswordDialog();
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Toast.Show(this, "Password changed. Sign in with your new password");
            };
        }

        private void OpenDashboard(User user)
        {
            var dashboard = new Dashboard(user);
            dashboard.FormClosed += (_, _) =>
            {
                Enabled = true;
                txtpasslog.Text = "";   // the next person must not find the last one's password typed in
                if (dashboard.LoggedOut) Show(); // Logout returns here; closing the window ends the app
                else Close();
            };
            // The dashboard paints while it is invisible and fades in over this window, which hides after that
            Enabled = false;   // a double-click on Login must not open two dashboards
            Motion.FadeIn(dashboard, 220, done: () => { Hide(); Enabled = true; });
            dashboard.Show();
        }

        private void OpenSignUp()
        {
            var signUp = new SignUp();
            signUp.FormClosed += (_, _) =>
            {
                Show();
                if (signUp.CreatedEmail is not null)   // came back from a successful sign-up
                {
                    txtemaillog.Text = signUp.CreatedEmail;
                    txtpasslog.Focus();
                    Toast.Show(this, "Account created. Sign in with your new password");
                }
            };
            Hide();
            signUp.Show();
        }
    }
}
