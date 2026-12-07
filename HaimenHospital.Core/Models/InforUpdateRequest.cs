using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class InforUpdateRequest
    {
        public Guid WarningId { get; set; } = Guid.NewGuid();
        public Guid AdminId { get; set; } 
        public Guid UserId {  get; set; } 
        public string Subject { get; set; } = "";
        public DateTime RequestedAt {  get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public RequestStatus Status {  get; set; }
    }
}
