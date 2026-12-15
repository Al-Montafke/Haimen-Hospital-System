using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class UserWarning
    {
        public Guid WarningId { get; set; } = Guid.NewGuid();
        public Guid AdminId { get; set; } 
        public Guid UserId {  get; set; } 
        public string UserName { get; set; } = "";   // who it was sent to, joined from Users for the lists
        public string Reason { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
