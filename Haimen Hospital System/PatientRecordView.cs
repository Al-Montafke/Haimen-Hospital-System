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
    public partial class PatientRecordView : UserControl
    {
        private readonly FormValidator _validator;

        public PatientRecordView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Require(txtEditDiagnoses, "Enter the diagnoses");
            // Icons (kept out of the designer file on purpose)
            btnAttachFiles.IconGlyph = Theme.Glyph.Add;
            btnSaveRecord.IconGlyph = Theme.Glyph.Check;
            FlowFit.Apply(flowRecords);
        }

        private Guid _doctorId;
        private Guid _patientId;
        private PatientRecord? _selected;   // null = the next Save creates a new record
        private bool _readOnly;             // true for anyone who isn't a doctor (a receptionist)

        public PatientRecordView(User viewer, User patient) : this()
        {
            _doctorId = viewer.UserId;
            _patientId = patient.UserId;
            identityBlockPatient.ShowUser(patient);

            // Only a doctor writes records (FR29, NFR3). Anyone else gets the same page, read only:
            // no edit buttons are wired at all, and the text boxes can't be typed in
            _readOnly = !RecordService.CanEdit(viewer.Role);
            if (_readOnly)
            {
                flowEditButtons.Visible = false;
                lblPageSub.Text = "Read this patient's records. Only a doctor can change them.";
                lblEditDiagnosesCaption.Text = "Diagnoses";
                lblEditNotesCaption.Text = "Notes";
                lblEditPrescriptionCaption.Text = "Prescription";
                lblEditAttachmentsCaption.Text = "Attachments";
                foreach (var box in new[] { txtEditDiagnoses, txtEditPrescription, txtEditNotes })
                {
                    var back = box.BackColor;   // ReadOnly turns a TextBox grey; keep the theme's colour
                    box.ReadOnly = true;
                    box.BackColor = back;
                }
            }
            else
            {
                var btnNewRecord = new ModernButton { Text = "New record", Variant = ButtonVariant.Ghost,
                                                      Size = btnRemoveAttachment.Size, Margin = btnRemoveAttachment.Margin };
                btnNewRecord.Click += (_, _) => SelectRecord(null);
                flowEditButtons.Controls.Add(btnNewRecord);

                btnSaveRecord.Click += (_, _) => SaveRecord();
                btnAttachFiles.Click += (_, _) => AttachFile();
                btnRemoveAttachment.Click += (_, _) => RemoveAttachment();
            }
            // Everyone who can see a record can open its files
            lvEditAttachments.ShowItemToolTips = true;
            lvEditAttachments.DoubleClick += (_, _) =>
            {
                if (lvEditAttachments.SelectedItems.Count > 0 && lvEditAttachments.SelectedItems[0].Tag is Attachment a)
                    AttachmentOpener.Open(this, a);
            };
            ShowRecords();
        }

        private static RecordService Records() => new(new SqlRecordRepository());

        private void ShowRecords(Guid? select = null)
        {
            foreach (var old in flowRecords.Controls.OfType<RecordCardView>().ToList())
            {
                flowRecords.Controls.Remove(old);
                old.Dispose();
            }

            var records = Records().ForPatient(_patientId);
            foreach (var record in records)
            {
                var card = new RecordCardView();
                card.Fill(record);
                card.Click += (_, _) => SelectRecord(record);
                flowRecords.Controls.Add(card);
            }
            SelectRecord(records.FirstOrDefault(r => r.RecordId == select) ?? records.FirstOrDefault());
        }

        private void SelectRecord(PatientRecord? record)
        {
            _selected = record;
            foreach (var card in flowRecords.Controls.OfType<RecordCardView>()) card.MarkSelected(card.RecordId == record?.RecordId);
            lblEditCaption.Text = _readOnly
                ? (record is null ? "No records yet" : $"Record of {record.Date:dd MMM yyyy} (view only)")
                : (record is null ? "New record" : $"Update record of {record.Date:dd MMM yyyy}");
            txtEditDiagnoses.Text = record?.Diagnoses ?? "";
            txtEditPrescription.Text = record?.Prescription ?? "";
            txtEditNotes.Text = record?.Notes ?? "";
            ShowAttachments();
        }

        private void ShowAttachments()
        {
            lvEditAttachments.Items.Clear();
            if (_selected is null) return;
            foreach (var a in _selected.Attachments)
                lvEditAttachments.Items.Add(new ListViewItem(new[] { a.Name, a.Format.ToUpper(), SizeText(a.SizeBytes), a.Description }) { Tag = a, ToolTipText = "Double-click to open" });
        }

        public static string SizeText(long bytes) =>
            bytes < 1024 * 1024 ? $"{bytes / 1024.0:0.#} KB" : $"{bytes / (1024.0 * 1024):0.#} MB";

        private void SaveRecord()
        {
            if (!_validator.Validate()) return;
            var isNew = _selected is null;
            try
            {
                var saved = Records().Save(_selected, _patientId, _doctorId,
                                           txtEditDiagnoses.Text, txtEditPrescription.Text, txtEditNotes.Text, DateTime.Now);
                ShowRecords(saved.RecordId);
                (FindForm() as Dashboard)?.SetStatus(isNew ? "Record created" : "Record updated");
            }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (SqlException) { ShowError("Can't reach the database. Is LocalDB running?"); }
        }

        private void AttachFile()
        {
            if (_selected is null) { ShowError("Save the record first, then attach files to it"); return; }
            using var dialog = new AttachFilesDialog();
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
            try
            {
                Records().Attach(_selected, dialog.FileName, File.ReadAllBytes(dialog.FilePath), dialog.Description);
                ShowAttachments();
                (FindForm() as Dashboard)?.SetStatus($"Attached {dialog.FileName}");
            }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { ShowError("That file can't be read. Is it open in another app?"); }
            catch (SqlException) { ShowError("Can't reach the database. Is LocalDB running?"); }
        }

        private void RemoveAttachment()
        {
            if (_selected is null || lvEditAttachments.SelectedItems.Count == 0
                || lvEditAttachments.SelectedItems[0].Tag is not Attachment attachment)
            {
                ShowError("Choose an attachment to remove");
                return;
            }
            try
            {
                Records().RemoveAttachment(_selected, attachment);
                ShowAttachments();
                (FindForm() as Dashboard)?.SetStatus($"Removed {attachment.Name}");
            }
            catch (SqlException) { ShowError("Can't reach the database. Is LocalDB running?"); }
        }

        private void ShowError(string message)
        {
            if (FindForm() is Form form) Toast.Show(form, message, isError: true);
        }
    }
}
