using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class ResetPasswordDialog : Form
    {
        private readonly FormValidator _validator;

        public ResetPasswordDialog()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Email(txtResetEmail)
                .Password(txtNewPassword)
                .Require(txtConfirmPassword, "Repeat the new password")
                .Matches(txtNewPassword, txtConfirmPassword, "The passwords do not match");
            btnResetConfirm.Click += (_, _) =>
            {
                if (_validator.Validate()) Toast.Show(this, "Reset link ready to send");
            };
            // Icons (kept out of the designer file on purpose)
            txtResetEmail.IconGlyph = Theme.Glyph.Mail;
            txtNewPassword.IconGlyph = Theme.Glyph.Lock;
            txtConfirmPassword.IconGlyph = Theme.Glyph.Lock;
            Motion.FadeIn(this);
        }
    }
}
