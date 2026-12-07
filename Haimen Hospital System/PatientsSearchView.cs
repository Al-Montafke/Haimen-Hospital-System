using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class PatientsSearchView : UserControl
    {
        private readonly FormValidator _validator;

        public PatientsSearchView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .NationalId(textNationalId);
            btnSearch.Click += (_, _) =>
            {
                if (_validator.Validate()) (FindForm() as Dashboard)?.SetStatus("Search ready to run");
            };
            // Icons (kept out of the designer file on purpose)
            textNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            btnViewRecord.IconGlyph = Theme.Glyph.Document;
        }
    }
}
