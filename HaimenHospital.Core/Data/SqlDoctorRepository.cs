using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data;

public class SqlDoctorRepository : IDoctorRepository
{
    public List<Doctor> GetAll()
    {
        using var connection = Db.Open();
        using var command = new SqlCommand(
            @"SELECT u.UserId, u.Email, u.Name,
                     d.Speciality, d.ExperienceYears, d.Room, d.PhotoPath
              FROM Doctors d
              JOIN Users u on u.UserId = d.UserId
              ORDER BY u.Name
              ", connection);

        var doctors = new List<Doctor>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            doctors.Add(Map(reader));
        return doctors;
    }

    private static Doctor Map(SqlDataReader r) => new()
    {
        UserId = r.GetGuid(r.GetOrdinal("UserId")),
        Email = r.GetString(r.GetOrdinal("Email")),
        Name = r.GetString(r.GetOrdinal("Name")),
        Speciality = r.GetString(r.GetOrdinal("Speciality")),
        ExperienceYears = r.GetInt32(r.GetOrdinal("ExperienceYears")),
        Room = r.GetInt32(r.GetOrdinal("Room")),
        PhotoPath = r["PhotoPath"] as string,
    };

}

