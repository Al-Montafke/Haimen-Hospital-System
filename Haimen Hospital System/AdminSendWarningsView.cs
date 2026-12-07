using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AdminSendWarningsView : UserControl
    {
        private readonly FormValidator _validator;

        public AdminSendWarningsView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .NationalId(txtNationalId)
                .ComboSelected(cmbWarningReason, "Choose a reason")
                .MinLength(txtWarningMessage, 10, "Write at least 10 characters");
            btnSendWarning.Click += (_, _) =>
            {
                if (_validator.Validate()) (FindForm() as Dashboard)?.SetStatus("Warning ready to send");
            };
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            btnSendWarning.IconGlyph = Theme.Glyph.Warning;
        }
    }
}
