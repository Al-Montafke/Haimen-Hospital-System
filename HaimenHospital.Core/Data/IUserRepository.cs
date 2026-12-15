using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data;

// What the rest of the app needs from "wherever users are stored".
// The real one talks to SQL Server; the tests use an in-memory fake.
public interface IUserRepository
{
    User? GetByEmail(string email);
    bool EmailExists(string email);
    bool NationalIdExists(string nationalId);
    void Add(User user);
    void UpdatePasswordHash(Guid userId, string passwordHash);
    User? GetByNationalId(string nationalId);
    List<User> GetNewestPatients(int count);
}
