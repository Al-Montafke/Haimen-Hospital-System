using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    public class RecordService
    {
        public const long MaxFileBytes = 10 * 1024 * 1024;   // 10 MB
        private static readonly HashSet<string> AllowedFormats =
            new(StringComparer.OrdinalIgnoreCase) { "pdf", "jpg", "jpeg", "png", "docx", "txt" };

        private readonly IRecordRepository _records;

        public RecordService(IRecordRepository records) => _records = records;

        // Only a doctor writes or changes medical records; a receptionist may only read them (FR29, NFR3)
        public static bool CanEdit(Role role) => role == Role.Doctor;

        public List<PatientRecord> ForPatient(Guid patientId) => _records.GetForPatient(patientId);

        public List<PatientRecord> ForDoctor(Guid doctorId) => _records.GetForDoctor(doctorId);

        // No record selected = the doctor's first save creates it. A selected record is updated instead.
        public PatientRecord Save(PatientRecord? selected, Guid patientId, Guid doctorId,
                                  string diagnoses, string prescription, string notes, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(diagnoses))
                throw new InvalidOperationException("Enter the diagnoses");

            if (selected is null)
            {
                var record = new PatientRecord
                {
                    PatientId = patientId,
                    DoctorId = doctorId,
                    Date = now,
                    Diagnoses = diagnoses.Trim(),
                    Prescription = prescription.Trim(),
                    Notes = notes.Trim(),
                };
                _records.Add(record);
                return record;
            }

            selected.Diagnoses = diagnoses.Trim();
            selected.Prescription = prescription.Trim();
            selected.Notes = notes.Trim();
            _records.Update(selected);
            return selected;
        }

        public Attachment Attach(PatientRecord? record, string fileName, byte[] content, string description)
        {
            if (record is null)
                throw new InvalidOperationException("Save the record first, then attach files to it");

            var format = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();
            if (!AllowedFormats.Contains(format))
                throw new InvalidOperationException("That file type can't be attached. Use PDF, JPG, PNG, DOCX or TXT");
            if (content.Length == 0)
                throw new InvalidOperationException("That file is empty");
            if (content.Length > MaxFileBytes)
                throw new InvalidOperationException("Files must be 10 MB or smaller");

            var attachment = new Attachment
            {
                RecordId = record.RecordId,
                Name = fileName,
                SizeBytes = content.Length,
                Format = format,
                Description = description.Trim(),
            };
            _records.AddAttachment(attachment, content);
            record.Attachments.Add(attachment);
            return attachment;
        }

        // The stored bytes, so the screen can open the file
        public byte[] ContentOf(Attachment attachment) =>
            _records.GetAttachmentContent(attachment.AttachmentId)
            ?? throw new InvalidOperationException("That file is no longer stored");

        public void RemoveAttachment(PatientRecord record, Attachment attachment)
        {
            _records.RemoveAttachment(attachment.AttachmentId);
            record.Attachments.Remove(attachment);
        }
    }
}
