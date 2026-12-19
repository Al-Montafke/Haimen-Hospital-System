using HaimenHospital.Core.Data;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;

namespace Haimen_Hospital_System
{
    public partial class ResetPasswordDialog : Form
    {
        private readonly FormValidator _validator;
        private readonly PasswordResetService _reset = new(
            new SqlUserRepository(), new FileMailSender(), new VerificationCodes());

        // The code box is made here, in the empty space above the buttons, so the designer file stays as it is
        private readonly Panel pnlCode;
        private readonly RoundedInput txtCode;
        private readonly Tween _codeReveal = new(0f);
        private int _baseHeight;   // the window's height without the code box
        private bool _codeSent;    // false: the button sends the code. true: the button changes the password

        public ResetPasswordDialog()
        {
            InitializeComponent();

            txtCode = new RoundedInput { Dock = DockStyle.Fill, PlaceholderText = "6 digits", MaxLength = 6 };
            var lblCodeCaption = new Label
            {
                Text = "Code from the email",
                Dock = DockStyle.Top,
                Height = LogicalToDeviceUnits(22),
                Font = lblResetEmailCaption.Font,
                ForeColor = lblResetEmailCaption.ForeColor,
                TextAlign = ContentAlignment.BottomLeft,
            };
            pnlCode = new Panel { Dock = DockStyle.Top, Height = LogicalToDeviceUnits(70), Visible = false };
            pnlCode.Controls.Add(txtCode);
            pnlCode.Controls.Add(lblCodeCaption);
            pnlResetSpacer.Controls.Add(pnlCode);

            Theme.Apply(this);

            // The window grows to make room for the code box, and shrinks back
            _codeReveal.Changed += (_, _) => Height = _baseHeight + (int)(LogicalToDeviceUnits(78) * _codeReveal.Value);
            _codeReveal.Completed += (_, _) => { if (!_codeSent) pnlCode.Visible = false; };
            Disposed += (_, _) => _codeReveal.Dispose();

            // Inline validation: rules are registered once, the action button runs them
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Email(txtResetEmail)
                .Password(txtNewPassword)
                .Require(txtConfirmPassword, "Repeat the new password")
                .Matches(txtNewPassword, txtConfirmPassword, "The passwords do not match")
                .Custom(txtCode, () => !_codeSent || txtCode.Text.Trim().Length == 6, "Type the 6-digit code");
            errorProvider.SetIconPadding(txtCode, -32);

            btnResetConfirm.Text = "Send code";
            btnResetConfirm.Click += (_, _) => Confirm();
            btnResetCancel.DialogResult = DialogResult.Cancel;
            // A code belongs to one email, so changing the email starts again
            txtResetEmail.TextChanged += (_, _) => { if (_codeSent) ShowCodeStage(false); };

            // Icons (kept out of the designer file on purpose)
            txtResetEmail.IconGlyph = Theme.Glyph.Mail;
            txtNewPassword.IconGlyph = Theme.Glyph.Lock;
            txtConfirmPassword.IconGlyph = Theme.Glyph.Lock;
            txtCode.IconGlyph = Theme.Glyph.Lock;
            Motion.FadeIn(this);
        }

        // First press sends the code, second press changes the password
        private void Confirm()
        {
            if (!_validator.Validate()) return;
            try
            {
                if (!_codeSent)
                {
                    _reset.SendCode(txtResetEmail.Text, DateTime.Now);
                    ShowCodeStage(true);
                    Toast.Show(this, "If that email has an account, a code has been sent");
                }
                else
                {
                    _reset.Reset(txtResetEmail.Text, txtCode.Text, txtNewPassword.Text, DateTime.Now);
                    DialogResult = DialogResult.OK;   // closes the dialog; Login shows the good news
                }
            }
            catch (InvalidOperationException ex)
            {
                Toast.Show(this, ex.Message, isError: true);
            }
            catch (SqlException)
            {
                Toast.Show(this, "Can't reach the database. Is LocalDB running?", isError: true);
            }
        }

        private void ShowCodeStage(bool sent)
        {
            if (_baseHeight == 0) _baseHeight = Height;
            _codeSent = sent;
            txtCode.Text = "";
            btnResetConfirm.Text = sent ? "Reset password" : "Send code";
            if (sent) pnlCode.Visible = true;
            _codeReveal.To(sent ? 1f : 0f, 260);
            if (sent) txtCode.Box.Focus();
        }
    }
}
