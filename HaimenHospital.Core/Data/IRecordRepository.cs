using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IRecordRepository
    {
        List<PatientRecord> GetForPatient(Guid patientId);   // newest first, each with its attachments
        void Add(PatientRecord record);
        void Update(PatientRecord record);
        void AddAttachment(Attachment attachment, byte[] content);
        void RemoveAttachment(Guid attachmentId);
    }
}
