using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IBugReportRepository
    {
        List<BugReport> GetAll();   // newest first
        void Add(BugReport report);
    }
}
