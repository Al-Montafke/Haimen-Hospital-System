namespace Haimen_Hospital_System
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Icons and placeholder text (kept out of the designer file on purpose)
            txtemail.IconGlyph = Theme.Glyph.Mail;
            txtemail.PlaceholderText = "you@example.com";
            txtnId.IconGlyph = Theme.Glyph.Contact;
            txtnId.PlaceholderText = "Your national ID";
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
