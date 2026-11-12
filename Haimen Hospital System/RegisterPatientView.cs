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
        public RegisterPatientView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            txtEmail.IconGlyph = Theme.Glyph.Mail;
            btnRegisterConfirm.IconGlyph = Theme.Glyph.Add;
        }
    }
}
