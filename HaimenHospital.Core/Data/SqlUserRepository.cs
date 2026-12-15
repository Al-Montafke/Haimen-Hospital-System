using HaimenHospital.Core.Models;
using Microsoft.Data.SqlClient;

namespace HaimenHospital.Core.Data;

public class SqlUserRepository : IUserRepository
{
    public User? GetByEmail(string email) => FindOne("u.Email = @value", email);
    public User? GetByNationalId(string nationalId) => FindOne("u.NationalId = @value", nationalId);

    private static User? FindOne(string where, string value)
    {
        using var connection = Db.Open();
        using var command = new SqlCommand(
            @"SELECT u.UserId, u.Role, u.Name, u.NationalId, u.Gender, u.Email, u.Birthday, u.Ethnicity, u.PasswordHash, u.CreatedAt,
                     d.Speciality, d.ExperienceYears, d.Room, d.PhotoPath
              FROM Users u
              LEFT JOIN Doctors d ON d.UserId = u.UserId
              WHERE " + where, connection);   // 'where' is always one of the two fixed strings above, never user input
        command.Parameters.AddWithValue("@value", value);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public bool EmailExists(string email) =>
        Count("SELECT COUNT(*) FROM Users WHERE Email = @value", email) > 0;

    public bool NationalIdExists(string nationalId) =>
        Count("SELECT COUNT(*) FROM Users WHERE NationalId = @value", nationalId) > 0;

    public void Add(User user)
    {
        using var connection = Db.Open();
        using var command = new SqlCommand(
            @"INSERT INTO Users (UserId, Role, Name, NationalId, Gender, Email, Birthday, Ethnicity, PasswordHash)
              VALUES (@id, @role, @name, @nationalId, @gender, @email, @birthday, @ethnicity, @passwordHash)", connection);
        command.Parameters.AddWithValue("@id", user.UserId);
        command.Parameters.AddWithValue("@role", user.Role.ToString());
        command.Parameters.AddWithValue("@name", user.Name);
        command.Parameters.AddWithValue("@nationalId", user.NationalId);
        command.Parameters.AddWithValue("@gender", user.Gender);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@birthday",
            user.Birthday == default ? DBNull.Value : user.Birthday.ToDateTime(TimeOnly.MinValue));
        command.Parameters.AddWithValue("@ethnicity", user.Ethnicity);
        command.Parameters.AddWithValue("@passwordHash",
            string.IsNullOrEmpty(user.PasswordHash) ? DBNull.Value : user.PasswordHash);
        command.ExecuteNonQuery();
    }

    private static int Count(string sql, string value)
    {
        using var connection = Db.Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@value", value);
        return (int)command.ExecuteScalar()!;
    }

    public void UpdatePasswordHash(Guid userId, string passwordHash)
    {
        using var connection = Db.Open();
        using var command = new SqlCommand(
            "UPDATE Users SET PasswordHash = @passwordHash WHERE UserId = @id", connection);
        command.Parameters.AddWithValue("@passwordHash", passwordHash);
        command.Parameters.AddWithValue("@id", userId);
        command.ExecuteNonQuery();
    }

    public List<User> GetNewestPatients(int count)
    {
        using var connection = Db.Open();
        using var command = new SqlCommand(
            @"SELECT TOP (@count) UserId, Role, Name, NationalId, Gender, Email, Birthday, Ethnicity, PasswordHash, CreatedAt
            FROM Users
            WHERE Role = N'Patient'
            ORDER BY CreatedAt DESC", connection
            );
        command.Parameters.AddWithValue("@count", count);

        var patients = new List<User>();
        using var reader = command.ExecuteReader();
        while (reader.Read()) patients.Add(Map(reader));
        return patients;
    }

    // Turns one row into the right User subclass, using the Role column
    private static User Map(SqlDataReader r)
    {
        var id = r.GetGuid(r.GetOrdinal("UserId"));
        var role = Enum.Parse<Role>(r.GetString(r.GetOrdinal("Role")));

        User user = role switch
        {
            Role.Doctor => new Doctor { UserId = id },
            Role.Receptionist => new Receptionist { UserId = id },
            Role.Admin => new Admin { UserId = id },
            _ => new Patient { UserId = id }
        };

        user.Name = r.GetString(r.GetOrdinal("Name"));
        user.NationalId = r.GetString(r.GetOrdinal("NationalId"));
        user.Gender = r.GetString(r.GetOrdinal("Gender"));
        user.Email = r.GetString(r.GetOrdinal("Email"));
        user.Ethnicity = r.GetString(r.GetOrdinal("Ethnicity"));
        user.PasswordHash = r["PasswordHash"] as string ?? "";
        user.CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt"));
        if (r["Birthday"] is DateTime birthday) user.Birthday = DateOnly.FromDateTime(birthday);

        if (user is Doctor doctor)   // only doctors have the extra columns from the Doctors table
        {
            doctor.Speciality = r.GetString(r.GetOrdinal("Speciality"));
            doctor.ExperienceYears = r.GetInt32(r.GetOrdinal("ExperienceYears"));
            doctor.Room = r.GetInt32(r.GetOrdinal("Room"));
            doctor.PhotoPath = r["PhotoPath"] as string;
        }
        return user;
    }
}
