using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class Attachment
    {
        public Guid AttachmentId { get; set; } = Guid.NewGuid();
        public Guid PatientId { get; set; } 
        public string Name { get; set; } = "";
        public long SizeBytes { get; set; }
        public string Format { get; set; } = "";
        public string Description { get; set; } = "";
    }
}
