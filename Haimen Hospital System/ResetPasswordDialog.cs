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
        public ResetPasswordDialog()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            txtResetEmail.IconGlyph = Theme.Glyph.Mail;
            txtNewPassword.IconGlyph = Theme.Glyph.Lock;
            txtConfirmPassword.IconGlyph = Theme.Glyph.Lock;
            Motion.FadeIn(this);
        }
    }
}
