using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class BugReport
    {
        public Guid BugId { get; set; } = Guid.NewGuid();
        public Guid ReporterId { get; set; }
        public string ReporterName { get; set; } = "";   // joined from Users for the admin's list
        public string Description { get; set; } = "";
        public DateTime ReportedAt { get; set; } = DateTime.Now;
        public BugStatus Status { get; set; }
    }
}
