using System;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;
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
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            txtRequestSubject.IconGlyph = Theme.Glyph.Edit;
            btnSendRequest.IconGlyph = Theme.Glyph.Mail;
        }

        private readonly User? _admin;
        private User? _found;

        public AdminRequestInformationUpdateView(User admin) : this()
        {
            _admin = admin;
            identityBlockTarget.Visible = false;   // no sample person before a search
            btnSearch.Click += (_, _) => FindUser();
            btnSendRequest.Click += (_, _) => SendRequest();
            btnRequestCancel.Click += (_, _) => ClearForm();
        }

        private void SendRequest()
        {
            if (!_validator.Validate()) return;
            try
            {
                var service = new AdminService(new SqlWarningRepository(), new SqlInfoRequestRepository());
                service.RequestUpdate(_admin!.UserId, _found, txtRequestSubject.Text, dtpRequestDue.Value, DateTime.Now);
                var sent = $"Request sent to {_found!.Name}, due {dtpRequestDue.Value:dd MMM}";
                (FindForm() as Dashboard)?.SetStatus(sent);
                if (FindForm() is Form form) Toast.Show(form, sent);
                ClearForm();
            }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (SqlException) { ShowError("Can't reach the database. Is LocalDB running?"); }
        }

        private void ClearForm()
        {
            _found = null;
            identityBlockTarget.Visible = false;
            txtNationalId.Text = "";
            txtRequestSubject.Text = "";
            dtpRequestDue.Value = DateTime.Today.AddDays(7);
        }

        private void FindUser()
        {
            try
            {
                _found = new SqlUserRepository().GetByNationalId(txtNationalId.Text.Trim());
            }
            catch (SqlException) { ShowError("Can't reach the database. Is LocalDB running?"); return; }

            identityBlockTarget.Visible = _found != null;
            if (_found is null) { ShowError("No user has that national ID"); return; }
            identityBlockTarget.ShowUser(_found);
        }

        private void ShowError(string message)
        {
            if (FindForm() is Form form) Toast.Show(form, message, isError: true);
        }
    }
}
