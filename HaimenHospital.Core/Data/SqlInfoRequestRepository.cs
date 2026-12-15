using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data
{
    public class SqlInfoRequestRepository : IInfoRequestRepository
    {
        public List<InfoUpdateRequest> GetAll()
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"SELECT r.RequestId, r.AdminId, r.UserId, r.Subject, r.RequestedAt, r.DueDate, r.Status, u.Name AS UserName
                  FROM InfoUpdateRequests r
                  JOIN Users u ON u.UserId = r.UserId
                  ORDER BY r.RequestedAt DESC", connection);

            var requests = new List<InfoUpdateRequest>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                requests.Add(new InfoUpdateRequest
                {
                    RequestId = reader.GetGuid(reader.GetOrdinal("RequestId")),
                    AdminId = reader.GetGuid(reader.GetOrdinal("AdminId")),
                    UserId = reader.GetGuid(reader.GetOrdinal("UserId")),
                    Subject = reader.GetString(reader.GetOrdinal("Subject")),
                    RequestedAt = reader.GetDateTime(reader.GetOrdinal("RequestedAt")),
                    DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate")),
                    Status = Enum.Parse<RequestStatus>(reader.GetString(reader.GetOrdinal("Status"))),
                    UserName = reader.GetString(reader.GetOrdinal("UserName")),
                });
            return requests;
        }

        public void Add(InfoUpdateRequest r)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"INSERT INTO InfoUpdateRequests (RequestId, AdminId, UserId, Subject, RequestedAt, DueDate, Status)
                  VALUES (@id, @adminId, @userId, @subject, @requestedAt, @dueDate, @status)", connection);
            command.Parameters.AddWithValue("@id", r.RequestId);
            command.Parameters.AddWithValue("@adminId", r.AdminId);
            command.Parameters.AddWithValue("@userId", r.UserId);
            command.Parameters.AddWithValue("@subject", r.Subject);
            command.Parameters.AddWithValue("@requestedAt", r.RequestedAt);
            command.Parameters.AddWithValue("@dueDate", r.DueDate);
            command.Parameters.AddWithValue("@status", r.Status.ToString());
            command.ExecuteNonQuery();
        }
    }
}
