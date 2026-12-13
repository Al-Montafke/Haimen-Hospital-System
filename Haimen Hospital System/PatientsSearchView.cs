using HaimenHospital.Core.Models;
using HaimenHospital.Core.Data;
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
            // Icons (kept out of the designer file on purpose)
            textNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            btnViewRecord.IconGlyph = Theme.Glyph.Document;
        }

        private User? _found;
        private readonly User? _viewer;

        public PatientsSearchView(User viewer) : this()
        {
            _viewer = viewer;
            btnSearch.Click += (_, _) => Search();
            btnViewRecord.Click += (_, _) =>
            {
                if (_found is null) { ShowError("Search for a patient first"); return; }
                (FindForm() as Dashboard)?.OpenRecord(_found);
            };
        }

        private void Search()
        {
            if (!_validator.Validate()) return;
            var user = new SqlUserRepository().GetByNationalId(textNationalId.Text.Trim());
            if (user is not Patient)
            {
                _found = null;
                ShowError("No patient has that national ID");
                return;
            }
            _found = user;
            identityBlockResult.ShowUser(user);
        }

        private void ShowError(string message)
        {
            if (FindForm() is Form form) Toast.Show(form, message, isError: true);
        }
    }
}
