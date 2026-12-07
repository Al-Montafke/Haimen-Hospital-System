using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class RegisterPatientView : UserControl
    {
        private readonly FormValidator _validator;

        public RegisterPatientView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .NationalId(txtNationalId)
                .Email(txtEmail);
            btnRegisterConfirm.Click += (_, _) =>
            {
                if (_validator.Validate()) (FindForm() as Dashboard)?.SetStatus("Patient ready to register");
            };
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            txtEmail.IconGlyph = Theme.Glyph.Mail;
            btnRegisterConfirm.IconGlyph = Theme.Glyph.Add;
        }
    }
}
