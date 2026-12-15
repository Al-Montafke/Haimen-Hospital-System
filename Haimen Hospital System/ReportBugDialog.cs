using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;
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
                .MinLength(txtBugDescription, BugReportService.MinLength, $"Describe the problem in at least {BugReportService.MinLength} characters");
            btnReportCancel.Click += (_, _) => Close();

            // A running count, so the user can see how far they are from the minimum
            txtBugDescription.TextChanged += (_, _) =>
                lblDescCaption.Text = $"Describe the problem ({txtBugDescription.Text.Trim().Length} / {BugReportService.MinLength} characters)";
            btnSendReport.IconGlyph = Theme.Glyph.Bug;
            Motion.FadeIn(this);
        }

        private readonly User? _reporter;

        public ReportBugDialog(User reporter) : this()
        {
            _reporter = reporter;
            btnSendReport.Click += (_, _) => SendReport();
        }

        private void SendReport()
        {
            if (!_validator.Validate()) return;
            try
            {
                new BugReportService(new SqlBugReportRepository()).Report(_reporter!.UserId, txtBugDescription.Text, DateTime.Now);
                DialogResult = DialogResult.OK;   // closes the dialog; the dashboard shows "Report sent"
            }
            catch (InvalidOperationException ex) { Toast.Show(this, ex.Message, isError: true); }
            catch (SqlException) { Toast.Show(this, "Can't reach the database. Is LocalDB running?", isError: true); }
        }
    }
}
