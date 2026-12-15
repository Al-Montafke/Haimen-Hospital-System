using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    public class BugReportService
    {
        public const int MinLength = 500;    // A1 design, Figure 16: shorter reports don't give enough detail
        public const int MaxLength = 2000;   // the Description column is NVARCHAR(2000)

        private readonly IBugReportRepository _reports;

        public BugReportService(IBugReportRepository reports) => _reports = reports;

        public BugReport Report(Guid reporterId, string description, DateTime now)
        {
            var text = description.Trim();
            if (text.Length < MinLength)
                throw new InvalidOperationException($"Describe the problem in at least {MinLength} characters ({text.Length} so far)");
            if (text.Length > MaxLength)
                throw new InvalidOperationException($"Keep the report under {MaxLength} characters");

            var report = new BugReport
            {
                ReporterId = reporterId,
                Description = text,
                ReportedAt = now,
                Status = BugStatus.Open,
            };
            _reports.Add(report);
            return report;
        }

        public List<BugReport> All() => _reports.GetAll();
    }
}
