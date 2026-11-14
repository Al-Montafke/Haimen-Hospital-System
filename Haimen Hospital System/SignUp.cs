namespace Haimen_Hospital_System
{
    public partial class SignUp : Form
    {
        private readonly FormValidator _validator;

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
                if (_validator.Validate()) Toast.Show(this, "Account ready to create");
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
