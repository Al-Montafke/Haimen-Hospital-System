using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IRecordRepository
    {
        List<PatientRecord> GetForPatient(Guid patientId);   // newest first, each with its attachments
        List<PatientRecord> GetForDoctor(Guid doctorId);     // newest first, without attachments (cards don't show them)
        void Add(PatientRecord record);
        void Update(PatientRecord record);
        void AddAttachment(Attachment attachment, byte[] content);
        void RemoveAttachment(Guid attachmentId);
        byte[]? GetAttachmentContent(Guid attachmentId);   // null when the file is gone
    }
}
