using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class FakeBugReportRepository : IBugReportRepository
    {
        public List<BugReport> Items { get; } = new();
        public List<BugReport> GetAll() => Items.OrderByDescending(b => b.ReportedAt).ToList();
        public void Add(BugReport report) => Items.Add(report);
    }
}
