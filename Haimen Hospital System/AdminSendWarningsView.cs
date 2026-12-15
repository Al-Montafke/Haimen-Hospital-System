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
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            btnSendWarning.IconGlyph = Theme.Glyph.Warning;
        }

        private readonly User? _admin;
        private User? _found;

        public AdminSendWarningsView(User admin) : this()
        {
            _admin = admin;
            identityBlockTarget.Visible = false;   // no sample person before a search
            cmbWarningReason.Items.Add("Missed appointment");   // the seeded warning's reason, so the admin can send it too
            btnSearch.Click += (_, _) => FindUser();
            btnSendWarning.Click += (_, _) => SendWarning();
            btnWarningCancel.Click += (_, _) => ClearForm();
        }

        private void SendWarning()
        {
            if (!_validator.Validate()) return;
            try
            {
                var service = new AdminService(new SqlWarningRepository(), new SqlInfoRequestRepository());
                service.SendWarning(_admin!.UserId, _found, cmbWarningReason.SelectedItem?.ToString() ?? "", txtWarningMessage.Text, DateTime.Now);
                (FindForm() as Dashboard)?.SetStatus($"Warning sent to {_found!.Name}");
                if (FindForm() is Form form) Toast.Show(form, $"Warning sent to {_found!.Name}");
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
            cmbWarningReason.SelectedIndex = -1;
            txtWarningMessage.Clear();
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
