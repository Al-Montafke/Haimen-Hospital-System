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
    public partial class MedicalRecordListView : UserControl
    {
        public MedicalRecordListView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            txtSearch.IconGlyph = Theme.Glyph.Search;
            txtDetailDiagnoses.ReadOnly = true;
            txtDetailPrescription.ReadOnly = true;
            txtDetailNotes.ReadOnly = true;
            picDetailDoctor.Initials = "SH";
            FlowFit.Apply(flowRecords);
        }

        private List<PatientRecord> _records = new();
        private Dictionary<Guid, Doctor> _doctors = new();

        public MedicalRecordListView(User patient, Guid? openRecord = null) : this()
        {
            _records = new RecordService(new SqlRecordRepository()).ForPatient(patient.UserId);
            _doctors = new SqlDoctorRepository().GetAll().ToDictionary(d => d.UserId);
            txtSearch.PlaceholderText = "Record ID";
            txtSearch.Box.TextChanged += (_, _) => ShowRecords(txtSearch.Text.Trim());
            lvDetailAttachments.ShowItemToolTips = true;
            lvDetailAttachments.DoubleClick += (_, _) =>
            {
                if (lvDetailAttachments.SelectedItems.Count > 0 && lvDetailAttachments.SelectedItems[0].Tag is Attachment a)
                    AttachmentOpener.Open(this, a);
            };
            ShowRecords("");
            if (_records.FirstOrDefault(r => r.RecordId == openRecord) is PatientRecord chosen) ShowDetails(chosen);
        }

        private void ShowRecords(string filter)
        {
            foreach (var old in flowRecords.Controls.Cast<Control>().ToList())
            {
                flowRecords.Controls.Remove(old);
                old.Dispose();
            }

            var shown = _records.Where(r => r.RecordId.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var record in shown)
            {
                var card = new RecordCardView();
                card.Fill(record);
                card.Click += (_, _) => ShowDetails(record);
                flowRecords.Controls.Add(card);
            }
            // Nothing to show: hide the details, or the page would keep the last record (or the designer's sample one)
            pnlDetails.Visible = shown.Count > 0;
            if (shown.Count > 0) ShowDetails(shown[0]);
            else flowRecords.Controls.Add(new Label
            {
                Text = _records.Count == 0 ? "You have no medical records yet" : "No record has that ID",
                AutoSize = true,
                Font = Theme.Body,
            });
        }

        private void ShowDetails(PatientRecord r)
        {
            foreach (var card in flowRecords.Controls.OfType<RecordCardView>()) card.MarkSelected(card.RecordId == r.RecordId);
            if (_doctors.TryGetValue(r.DoctorId, out var doctor))
            {
                lblDetailName.Text = doctor.Name;
                lblDetailProfession.Text = doctor.Speciality;
                lblDetailRoom.Text = $"R{doctor.Room}";
                picDetailDoctor.Initials = Avatar.InitialsOf(doctor.Name);
            }
            lblrecId.Text = r.RecordId.ToString();
            lbldate.Text = r.Date.ToString("dd MMM yyyy");
            txtDetailDiagnoses.Text = r.Diagnoses;
            txtDetailPrescription.Text = r.Prescription;
            txtDetailNotes.Text = r.Notes;

            lvDetailAttachments.Items.Clear();
            foreach (var a in r.Attachments)
                lvDetailAttachments.Items.Add(new ListViewItem(new[] { a.Name, a.Format.ToUpper(), PatientRecordView.SizeText(a.SizeBytes), a.Description }) { Tag = a, ToolTipText = "Double-click to open" });
        }
    }
}
