using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HaimenHospital.Core.Data
{
    public class SqlRecordRepository : IRecordRepository
    {
        public List<PatientRecord> GetForPatient(Guid patientId)
        {
            using var connection = Db.Open();
            var records = ReadRecords(connection,
                @"SELECT r.RecordId, r.PatientId, r.DoctorId, r.Diagnoses, r.Prescription, r.Notes, r.Date,
                         d.Name AS DoctorName, p.Name AS PatientName
                  FROM PatientRecords r
                  JOIN Users d ON d.UserId = r.DoctorId
                  JOIN Users p ON p.UserId = r.PatientId
                  WHERE r.PatientId = @id
                  ORDER BY r.Date DESC", patientId);

            LoadAttachments(connection, patientId, records);
            return records;
        }

        public List<PatientRecord> GetForDoctor(Guid doctorId)
        {
            using var connection = Db.Open();
            return ReadRecords(connection,
                @"SELECT r.RecordId, r.PatientId, r.DoctorId, r.Diagnoses, r.Prescription, r.Notes, r.Date,
                         d.Name AS DoctorName, p.Name AS PatientName
                  FROM PatientRecords r
                  JOIN Users d ON d.UserId = r.DoctorId
                  JOIN Users p ON p.UserId = r.PatientId
                  WHERE r.DoctorId = @id
                  ORDER BY r.Date DESC", doctorId);
        }

        // Both queries above select the same columns, so the rows are read in one place
        private static List<PatientRecord> ReadRecords(SqlConnection connection, string sql, Guid id)
        {
            var records = new List<PatientRecord>();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            while (reader.Read())
                records.Add(new PatientRecord
                {
                    RecordId = reader.GetGuid(reader.GetOrdinal("RecordId")),
                    PatientId = reader.GetGuid(reader.GetOrdinal("PatientId")),
                    DoctorId = reader.GetGuid(reader.GetOrdinal("DoctorId")),
                    Diagnoses = reader.GetString(reader.GetOrdinal("Diagnoses")),
                    Prescription = reader.GetString(reader.GetOrdinal("Prescription")),
                    Notes = reader.GetString(reader.GetOrdinal("Notes")),
                    Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                    DoctorName = reader.GetString(reader.GetOrdinal("DoctorName")),
                    PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                });
            return records;
        }

        // Same pattern as the doctors' working hours: one query for all of this patient's attachments,
        // and a Dictionary puts each one on its record in a single step.
        private static void LoadAttachments(SqlConnection connection, Guid patientId, List<PatientRecord> records)
        {
            if (records.Count == 0) return;
            var byId = records.ToDictionary(r => r.RecordId);

            using var command = new SqlCommand(
                @"SELECT a.AttachmentId, a.RecordId, a.Name, a.SizeBytes, a.Format, a.Description
                  FROM Attachments a
                  JOIN PatientRecords r ON r.RecordId = a.RecordId
                  WHERE r.PatientId = @id
                  ORDER BY a.Name", connection);
            command.Parameters.AddWithValue("@id", patientId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var attachment = new Attachment
                {
                    AttachmentId = reader.GetGuid(reader.GetOrdinal("AttachmentId")),
                    RecordId = reader.GetGuid(reader.GetOrdinal("RecordId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    SizeBytes = reader.GetInt64(reader.GetOrdinal("SizeBytes")),
                    Format = reader.GetString(reader.GetOrdinal("Format")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                };
                if (byId.TryGetValue(attachment.RecordId, out var record))
                    record.Attachments.Add(attachment);
            }
        }

        public void Add(PatientRecord r) => Save(
            @"INSERT INTO PatientRecords (RecordId, PatientId, DoctorId, Diagnoses, Prescription, Notes, Date)
              VALUES (@id, @patientId, @doctorId, @diagnoses, @prescription, @notes, @date)", r);

        // Only the doctor's three texts change. Who wrote the record and when stay as they were.
        public void Update(PatientRecord r) => Save(
            @"UPDATE PatientRecords SET Diagnoses = @diagnoses, Prescription = @prescription, Notes = @notes
              WHERE RecordId = @id", r);

        private static void Save(string sql, PatientRecord r)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", r.RecordId);
            command.Parameters.AddWithValue("@patientId", r.PatientId);
            command.Parameters.AddWithValue("@doctorId", r.DoctorId);
            command.Parameters.AddWithValue("@diagnoses", r.Diagnoses);
            command.Parameters.AddWithValue("@prescription", r.Prescription);
            command.Parameters.AddWithValue("@notes", r.Notes);
            command.Parameters.AddWithValue("@date", r.Date);
            command.ExecuteNonQuery();
        }

        public void AddAttachment(Attachment a, byte[] content)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"INSERT INTO Attachments (AttachmentId, RecordId, Name, SizeBytes, Format, Description, Content)
                  VALUES (@id, @recordId, @name, @size, @format, @description, @content)", connection);
            command.Parameters.AddWithValue("@id", a.AttachmentId);
            command.Parameters.AddWithValue("@recordId", a.RecordId);
            command.Parameters.AddWithValue("@name", a.Name);
            command.Parameters.AddWithValue("@size", a.SizeBytes);
            command.Parameters.AddWithValue("@format", a.Format);
            command.Parameters.AddWithValue("@description", a.Description);
            command.Parameters.Add("@content", SqlDbType.VarBinary, -1).Value = content;   // -1 = VARBINARY(MAX)
            command.ExecuteNonQuery();
        }

        public byte[]? GetAttachmentContent(Guid attachmentId)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand("SELECT Content FROM Attachments WHERE AttachmentId = @id", connection);
            command.Parameters.AddWithValue("@id", attachmentId);
            return command.ExecuteScalar() as byte[];
        }

        public void RemoveAttachment(Guid attachmentId)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand("DELETE FROM Attachments WHERE AttachmentId = @id", connection);
            command.Parameters.AddWithValue("@id", attachmentId);
            command.ExecuteNonQuery();
        }
    }
}
