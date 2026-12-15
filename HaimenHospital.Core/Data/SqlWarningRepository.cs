using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data
{
    public class SqlWarningRepository : IWarningRepository
    {
        public List<UserWarning> GetAll()
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"SELECT w.WarningId, w.AdminId, w.UserId, w.Reason, w.Message, w.SentAt, u.Name AS UserName
                  FROM UserWarnings w
                  JOIN Users u ON u.UserId = w.UserId
                  ORDER BY w.SentAt DESC", connection);

            var warnings = new List<UserWarning>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                warnings.Add(new UserWarning
                {
                    WarningId = reader.GetGuid(reader.GetOrdinal("WarningId")),
                    AdminId = reader.GetGuid(reader.GetOrdinal("AdminId")),
                    UserId = reader.GetGuid(reader.GetOrdinal("UserId")),
                    Reason = reader.GetString(reader.GetOrdinal("Reason")),
                    Message = reader.GetString(reader.GetOrdinal("Message")),
                    SentAt = reader.GetDateTime(reader.GetOrdinal("SentAt")),
                    UserName = reader.GetString(reader.GetOrdinal("UserName")),
                });
            return warnings;
        }

        public void Add(UserWarning w)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"INSERT INTO UserWarnings (WarningId, AdminId, UserId, Reason, Message, SentAt)
                  VALUES (@id, @adminId, @userId, @reason, @message, @sentAt)", connection);
            command.Parameters.AddWithValue("@id", w.WarningId);
            command.Parameters.AddWithValue("@adminId", w.AdminId);
            command.Parameters.AddWithValue("@userId", w.UserId);
            command.Parameters.AddWithValue("@reason", w.Reason);
            command.Parameters.AddWithValue("@message", w.Message);
            command.Parameters.AddWithValue("@sentAt", w.SentAt);
            command.ExecuteNonQuery();
        }
    }
}
