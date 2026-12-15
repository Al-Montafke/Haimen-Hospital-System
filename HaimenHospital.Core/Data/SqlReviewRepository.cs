using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data
{
    public class SqlReviewRepository : IReviewRepository
    {
        public List<Review> GetAll()
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"SELECT r.ReviewId, r.PatientId, r.DoctorId, r.Stars, r.Description,
                         d.Name AS DoctorName, p.Name AS PatientName,
                         (SELECT MAX(a.Date) FROM Appointments a
                          WHERE a.PatientId = r.PatientId AND a.DoctorId = r.DoctorId
                                AND a.Status = N'Completed') AS VisitDate
                  FROM Reviews r
                  JOIN Users d ON d.UserId = r.DoctorId
                  JOIN Users p ON p.UserId = r.PatientId", connection);

            var reviews = new List<Review>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                reviews.Add(new Review
                {
                    ReviewId = reader.GetGuid(reader.GetOrdinal("ReviewId")),
                    PatientId = reader.GetGuid(reader.GetOrdinal("PatientId")),
                    DoctorId = reader.GetGuid(reader.GetOrdinal("DoctorId")),
                    Stars = reader.GetByte(reader.GetOrdinal("Stars")),   // TINYINT comes back as a byte
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    DoctorName = reader.GetString(reader.GetOrdinal("DoctorName")),
                    PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                    VisitDate = reader["VisitDate"] as DateTime?,   // empty if there is no completed visit
                });
            return reviews;
        }

        public void Add(Review review)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"INSERT INTO Reviews (ReviewId, PatientId, DoctorId, Stars, Description)
                  VALUES (@id, @patientId, @doctorId, @stars, @description)", connection);
            command.Parameters.AddWithValue("@id", review.ReviewId);
            command.Parameters.AddWithValue("@patientId", review.PatientId);
            command.Parameters.AddWithValue("@doctorId", review.DoctorId);
            command.Parameters.AddWithValue("@stars", review.Stars);
            command.Parameters.AddWithValue("@description", review.Description);
            command.ExecuteNonQuery();
        }
    }
}
