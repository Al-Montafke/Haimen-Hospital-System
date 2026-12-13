using HaimenHospital.Core.Models;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Services;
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

        // Recently viewed patients, one list per signed-in user, kept while the app runs (static).
        // The Dictionary is keyed by the viewer's id, so one doctor never sees another's list (confidentiality).
        // Each List keeps the viewing order; with at most 5 in it, removing a repeat costs next to nothing.
        private static readonly Dictionary<Guid, List<User>> _recentByViewer = new();
        private const int MaxRecent = 5;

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
            identityBlockResult.Visible = false;   // no sample person before the first search
            ShowRecent();
        }

        private List<User> Recent()
        {
            var viewerId = _viewer?.UserId ?? Guid.Empty;
            if (!_recentByViewer.TryGetValue(viewerId, out var list))
            {
                list = new List<User>();
                _recentByViewer[viewerId] = list;
            }
            return list;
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
            identityBlockResult.Visible = true;
            Remember(user);
            ShowRecent();
        }

        private void Remember(User patient)
        {
            var recent = Recent();
            recent.RemoveAll(p => p.UserId == patient.UserId);   // each search loads a new object, so compare ids
            recent.Insert(0, patient);
            if (recent.Count > MaxRecent) recent.RemoveAt(MaxRecent);
        }

        // "Last visit" and "Doctor" come from the patient's newest medical record
        private void ShowRecent()
        {
            lvRecent.Items.Clear();   // removes the designer's sample rows
            var service = new RecordService(new SqlRecordRepository());
            foreach (var patient in Recent())
            {
                var latest = service.ForPatient(patient.UserId).FirstOrDefault();
                lvRecent.Items.Add(new ListViewItem(new[]
                {
                    patient.Name,
                    patient.NationalId,
                    latest?.Date.ToString("dd MMM yyyy") ?? "No records",
                    latest?.DoctorName ?? "",
                }));
            }
        }

        private void ShowError(string message)
        {
            if (FindForm() is Form form) Toast.Show(form, message, isError: true);
        }
    }
}
