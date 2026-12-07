using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AdminRequestInformationUpdateView : UserControl
    {
        private readonly FormValidator _validator;

        public AdminRequestInformationUpdateView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .NationalId(txtNationalId)
                .Require(txtRequestSubject, "Enter a subject for the request")
                .NotPast(dtpRequestDue);
            btnSendRequest.Click += (_, _) =>
            {
                if (_validator.Validate()) (FindForm() as Dashboard)?.SetStatus("Request ready to send");
            };
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            txtRequestSubject.IconGlyph = Theme.Glyph.Edit;
            btnSendRequest.IconGlyph = Theme.Glyph.Mail;
        }
    }
}
