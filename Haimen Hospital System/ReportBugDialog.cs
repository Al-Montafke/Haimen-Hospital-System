using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class ReportBugDialog : Form
    {
        private readonly FormValidator _validator;

        public ReportBugDialog()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .MinLength(txtBugDescription, 10, "Describe the problem in at least 10 characters");
            btnSendReport.Click += (_, _) =>
            {
                if (_validator.Validate()) Toast.Show(this, "Report ready to send");
            };
            btnSendReport.IconGlyph = Theme.Glyph.Bug;
            Motion.FadeIn(this);
        }
    }
}
