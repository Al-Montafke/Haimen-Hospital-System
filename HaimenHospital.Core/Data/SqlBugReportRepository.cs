using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data
{
    public class SqlBugReportRepository : IBugReportRepository
    {
        public List<BugReport> GetAll()
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"SELECT b.BugId, b.ReporterId, b.Description, b.ReportedAt, b.Status, u.Name AS ReporterName
                  FROM BugReports b
                  JOIN Users u ON u.UserId = b.ReporterId
                  ORDER BY b.ReportedAt DESC", connection);

            var reports = new List<BugReport>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                reports.Add(new BugReport
                {
                    BugId = reader.GetGuid(reader.GetOrdinal("BugId")),
                    ReporterId = reader.GetGuid(reader.GetOrdinal("ReporterId")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    ReportedAt = reader.GetDateTime(reader.GetOrdinal("ReportedAt")),
                    Status = Enum.Parse<BugStatus>(reader.GetString(reader.GetOrdinal("Status"))),
                    ReporterName = reader.GetString(reader.GetOrdinal("ReporterName")),
                });
            return reports;
        }

        public void Add(BugReport b)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"INSERT INTO BugReports (BugId, ReporterId, Description, ReportedAt, Status)
                  VALUES (@id, @reporterId, @description, @reportedAt, @status)", connection);
            command.Parameters.AddWithValue("@id", b.BugId);
            command.Parameters.AddWithValue("@reporterId", b.ReporterId);
            command.Parameters.AddWithValue("@description", b.Description);
            command.Parameters.AddWithValue("@reportedAt", b.ReportedAt);
            command.Parameters.AddWithValue("@status", b.Status.ToString());
            command.ExecuteNonQuery();
        }
    }
}
