using HaimenHospital.Core.Data;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;

namespace Haimen_Hospital_System
{
    public partial class SignUp : Form
    {
        private readonly FormValidator _validator;
        private readonly AuthService _auth = new(new SqlUserRepository(), new JsonNationalRegistry());

        // Set when an account was created, so Login can fill in the email
        public string? CreatedEmail { get; private set; }

        public SignUp()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Email(txtemail)
                .NationalId(txtnId)
                .Require(txtname, "Enter your full name")
                .Password(txtpass);
            btnsignup.Click += (_, _) =>
            {
                if (!_validator.Validate()) return;
                try
                {
                    var patient = _auth.SignUp(txtname.Text, txtemail.Text, txtnId.Text, txtpass.Text);
                    CreatedEmail = patient.Email;
                    Close();   // Login shows itself again and welcomes the new user
                }
                catch (InvalidOperationException ex)   // already has an account, or not in the registry
                {
                    Toast.Show(this, ex.Message, isError: true);
                }
                catch (SqlException)
                {
                    Toast.Show(this, "Can't reach the database. Is LocalDB running?", isError: true);
                }
            };

            // Icons and placeholder text (kept out of the designer file on purpose)
            txtemail.IconGlyph = Theme.Glyph.Mail;
            txtemail.PlaceholderText = "you@example.com";
            txtnId.IconGlyph = Theme.Glyph.Contact;
            txtnId.PlaceholderText = "ex: 1985-0819-4417";
            txtname.IconGlyph = Theme.Glyph.Contact;
            txtname.PlaceholderText = "Your full name";
            txtpass.IconGlyph = Theme.Glyph.Lock;
            txtpass.PlaceholderText = "Choose a password";

            Motion.FadeIn(this);
            Motion.Entrance(this, 14, 50, lblSignUp, lblSignUpSub, lblEmailCap, txtemail, lblnId, txtnId,
                lblname, txtname, lblPasswordCaption, txtpass, btnsignup, tblLogin);

            // ---- UI navigation only (no sign-up logic yet). Remove or replace later. ----
            lnklbllogin.LinkClicked += (_, _) => Close(); // Login shows itself again when this form closes
        }
    }
}
