using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class InfoUpdateRequest
    {
        public Guid RequestId { get; set; } = Guid.NewGuid();
        public Guid AdminId { get; set; } 
        public Guid UserId {  get; set; } 
        public string UserName { get; set; } = "";   // who it was sent to, joined from Users for the lists
        public string Subject { get; set; } = "";
        public DateTime RequestedAt {  get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; }
        public RequestStatus Status {  get; set; }
    }
}
