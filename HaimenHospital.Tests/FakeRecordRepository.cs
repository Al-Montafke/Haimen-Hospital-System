using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class FakeRecordRepository : IRecordRepository
    {
        public List<PatientRecord> Items { get; } = new();
        public Dictionary<Guid, byte[]> Files { get; } = new();   // attachment id -> file content

        public List<PatientRecord> GetForPatient(Guid patientId) =>
            Items.Where(r => r.PatientId == patientId).OrderByDescending(r => r.Date).ToList();

        public List<PatientRecord> GetForDoctor(Guid doctorId) =>
            Items.Where(r => r.DoctorId == doctorId).OrderByDescending(r => r.Date).ToList();

        public void Add(PatientRecord record) => Items.Add(record);

        public void Update(PatientRecord record)
        {
            var i = Items.FindIndex(r => r.RecordId == record.RecordId);
            Items[i] = record;
        }

        public void AddAttachment(Attachment attachment, byte[] content) => Files[attachment.AttachmentId] = content;
        public void RemoveAttachment(Guid attachmentId) => Files.Remove(attachmentId);
        public byte[]? GetAttachmentContent(Guid attachmentId) => Files.GetValueOrDefault(attachmentId);
    }
}
