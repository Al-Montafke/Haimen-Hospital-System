using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class PatientRecord
    {
        public Guid RecordId { get; set; } = Guid.NewGuid();
        public Guid PatientId { get; set; } 
        public Guid DoctorId { get; set; }  
        public string Diagnoses { get; set; } = "";
        public string Prescription { get; set; } = "";
        public string Notes { get; set; } = "";
        public DateTime Date { get; set; }
        public string DoctorName { get; set; } = "";
        public string PatientName { get; set; } = "";
        public List<Attachment> Attachments { get; } = new();
    }
}
