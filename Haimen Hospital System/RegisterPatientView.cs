using HaimenHospital.Core.Data;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;

namespace Haimen_Hospital_System
{
    public partial class RegisterPatientView : UserControl
    {
        private readonly FormValidator _validator;
        private readonly RegistrationService _registration = new(
            new SqlUserRepository(), new JsonNationalRegistry(), new FileMailSender(), new VerificationCodes());

        // The code box is made here, in a third column, so the designer file stays as it is
        private readonly Label lblCodeCaption;
        private readonly RoundedInput txtCode;
        private readonly ColumnStyle _codeColumn = new(SizeType.Absolute, 0);
        private readonly Tween _codeReveal = new(0f);
        private bool _codeSent;   // false: the button sends the code. true: the button registers

        public RegisterPatientView()
        {
            InitializeComponent();

            lblCodeCaption = new Label
            {
                Text = "CODE FROM THE EMAIL",
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Font = lblEmailCaption.Font,
                ForeColor = lblEmailCaption.ForeColor,
                Margin = new Padding(16, 0, 0, 0),
                Visible = false,
            };
            txtCode = new RoundedInput
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(16, 0, 0, 0),
                PlaceholderText = "6 digits",
                MaxLength = 6,
                Visible = false,
            };
            tblRegister.ColumnCount = 3;
            tblRegister.ColumnStyles.Add(_codeColumn);
            tblRegister.Controls.Add(lblCodeCaption, 2, 1);
            tblRegister.Controls.Add(txtCode, 2, 2);

            Theme.Apply(this);

            // The column grows from nothing when the code is sent, and shrinks away again
            _codeReveal.Changed += (_, _) => _codeColumn.Width = LogicalToDeviceUnits(220) * _codeReveal.Value;
            _codeReveal.Completed += (_, _) => { if (!_codeSent) lblCodeCaption.Visible = txtCode.Visible = false; };
            Disposed += (_, _) => _codeReveal.Dispose();

            // Inline validation: rules are registered once, the action button runs them
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .NationalId(txtNationalId)
                .Email(txtEmail)
                .Custom(txtCode, () => !_codeSent || txtCode.Text.Trim().Length == 6, "Type the 6-digit code");
            errorProvider.SetIconPadding(txtCode, -32);

            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            txtEmail.IconGlyph = Theme.Glyph.Mail;
            txtCode.IconGlyph = Theme.Glyph.Lock;
            btnRegisterConfirm.IconGlyph = Theme.Glyph.Add;
            btnRegisterConfirm.Text = "Send code";
            colRecent3.Text = "Email";

            // A change to the ID or email means any code already sent no longer applies
            txtNationalId.TextChanged += (_, _) => { if (_codeSent) ShowCodeStage(false); ShowRecord(); };
            txtEmail.TextChanged += (_, _) => { if (_codeSent) ShowCodeStage(false); ShowRecord(); };
            btnRegisterConfirm.Click += (_, _) => Confirm();
            btnRegisterCancel.Click += (_, _) => ClearForm();

            // No sample people: the card is empty and the list comes from the database
            identityBlockResult.ShowEmpty();
            lvRecent.Items.Clear();
            Load += (_, _) => ShowRecent();
        }

        // First press sends the code, second press registers
        private void Confirm()
        {
            if (!_validator.Validate()) return;
            try
            {
                if (!_codeSent)
                {
                    _registration.SendCode(txtNationalId.Text, txtEmail.Text, DateTime.Now);
                    ShowCodeStage(true);
                    Say("Code sent. Ask the patient to read it from their email");
                }
                else
                {
                    var patient = _registration.Register(txtNationalId.Text, txtEmail.Text, txtCode.Text, DateTime.Now);
                    ClearForm();
                    identityBlockResult.ShowUser(patient);   // now with their new user ID
                    ShowRecent();
                    Say($"{patient.Name} is registered. A confirmation email was sent");
                }
            }
            catch (InvalidOperationException ex)
            {
                Say(ex.Message, isError: true);
            }
            catch (SqlException)
            {
                Say("Can't reach the database. Is LocalDB running?", isError: true);
            }
        }

        private void ShowCodeStage(bool sent)
        {
            _codeSent = sent;
            txtCode.Text = "";
            btnRegisterConfirm.Text = sent ? "Register patient" : "Send code";
            if (sent) lblCodeCaption.Visible = txtCode.Visible = true;
            _codeReveal.To(sent ? 1f : 0f, 260);
            if (sent) txtCode.Box.Focus();
        }

        // The card fills as soon as the typed National ID is one the registry knows
        private void ShowRecord()
        {
            try
            {
                var record = _registration.Find(txtNationalId.Text);
                if (record is null)
                {
                    identityBlockResult.ShowEmpty();
                    return;
                }
                // Someone with an account isn't new, and the typed email isn't theirs
                bool taken = _registration.HasAccount(record.NationalId);
                identityBlockResult.ShowUser(record.ToPatient(taken ? "—" : txtEmail.Text.Trim(), ""));
                identityBlockResult.UserCode = taken ? "Has an account" : "Not registered";
            }
            catch (InvalidOperationException ex)   // the registry file can't be read
            {
                Say(ex.Message, isError: true);
            }
            catch (SqlException)
            {
                Say("Can't reach the database. Is LocalDB running?", isError: true);
            }
        }

        private void ClearForm()
        {
            txtNationalId.Text = "";
            txtEmail.Text = "";
            _validator.Clear();
        }

        private void ShowRecent()
        {
            try
            {
                lvRecent.Items.Clear();
                foreach (var patient in _registration.RecentPatients())
                    lvRecent.Items.Add(new ListViewItem(new[]
                    {
                        patient.Name,
                        patient.NationalId,
                        patient.CreatedAt.ToString("dd MMM yyyy"),
                        patient.Email,
                    }));
            }
            catch (SqlException)
            {
                Say("Can't reach the database. Is LocalDB running?", isError: true);
            }
        }

        private void Say(string message, bool isError = false)
        {
            if (FindForm() is Form form) Toast.Show(form, message, isError: isError);
        }
    }
}
