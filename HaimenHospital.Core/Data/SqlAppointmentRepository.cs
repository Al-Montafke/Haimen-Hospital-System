using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data
{
    public class SqlAppointmentRepository : IAppointmentRepository
    {
        private const string SelectWithNames =
            @"SELECT a.AppointmentId, a.PatientId, a.DoctorId,
a.BookedByReceptionistId,
                    a.Date, a.Reason, a.BookedAt, a.Status,
                    d.Name AS DoctorName, p.Name AS PatientName
            FROM Appointments a
            JOIN Users d ON d.UserId = a.DoctorId
            JOIN Users p ON p.UserId = a.PatientId ";



        public List<Appointment> GetForPatient(Guid patientId) =>
            Query(SelectWithNames + "WHERE a.PatientId = @value ORDER BY a.Date", patientId);

        public List<Appointment> GetForDoctor(Guid doctorId) =>
            Query(SelectWithNames + "WHERE a.DoctorId = @value ORDER BY a.Date", doctorId);

        public List<Appointment> GetFrom(DateTime from) =>
            Query(SelectWithNames + "WHERE a.Date >= @value ORDER BY a.Date", from);

        private static List<Appointment> Query(string sql, object value)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@value", value);

            var list = new List<Appointment>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                list.Add(Map(reader));
            return list;

        }

        private static Appointment Map(SqlDataReader r) => new()
        {
            AppointmentId = r.GetGuid(r.GetOrdinal("AppointmentId")),
            PatientId = r.GetGuid(r.GetOrdinal("PatientId")),
            DoctorId = r.GetGuid(r.GetOrdinal("DoctorId")),
            BookedByReceptionistId = r["BookedByReceptionistId"] as Guid?, // Since it's null when the patient is the one who booked

            Date = r.GetDateTime(r.GetOrdinal("Date")),
            Reason = r.GetString(r.GetOrdinal("Reason")),
            BookedAt = r.GetDateTime(r.GetOrdinal("BookedAt")),
            Status = Enum.Parse<AppointmentStatus>(r.GetString(r.GetOrdinal("Status"))),
            DoctorName = r.GetString(r.GetOrdinal("DoctorName")),
            PatientName = r.GetString(r.GetOrdinal("PatientName"))
        };

        public void Add(Appointment a)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"INSERT INTO Appointments (AppointmentId, PatientId, DoctorId, BookedByReceptionistId, Date, Reason, BookedAt, Status)
                  VALUES (@id, @patientId, @doctorId, @receptionistId, @date, @reason, @bookedAt, @status)", connection);
            command.Parameters.AddWithValue("@id", a.AppointmentId);
            command.Parameters.AddWithValue("@patientId", a.PatientId);
            command.Parameters.AddWithValue("@doctorId", a.DoctorId);
            command.Parameters.AddWithValue("@receptionistId", (object?)a.BookedByReceptionistId ?? DBNull.Value);
            command.Parameters.AddWithValue("@date", a.Date);
            command.Parameters.AddWithValue("@reason", a.Reason);
            command.Parameters.AddWithValue("@bookedAt", a.BookedAt);
            command.Parameters.AddWithValue("@status", a.Status.ToString());

            command.ExecuteNonQuery();
        }

        public void Update(Appointment a)
        {
            using var connection = Db.Open();
            using var command = new SqlCommand(
                @"UPDATE Appointments SET Date = @date, Status = @status WHERE
                  AppointmentId = @id", connection);
            command.Parameters.AddWithValue("@id", a.AppointmentId);
            command.Parameters.AddWithValue("@date", a.Date);
            command.Parameters.AddWithValue("@status", a.Status.ToString());
            
            command.ExecuteNonQuery();
        }
    }
}
