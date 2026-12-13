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
                "SELECT ReviewId, PatientId, DoctorId, Stars, Description FROM Reviews", connection);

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
