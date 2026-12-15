using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests;

// In-memory stand-in for the database, so AuthService can be tested without SQL Server.
// Keyed by email, ignoring case, like the real Email column.
public class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _byEmail = new(StringComparer.OrdinalIgnoreCase);

    public User? GetByEmail(string email) => _byEmail.GetValueOrDefault(email);
    public bool EmailExists(string email) => _byEmail.ContainsKey(email);
    public bool NationalIdExists(string nationalId) => _byEmail.Values.Any(u => u.NationalId == nationalId);
    public User? GetByNationalId(string nationalId) => _byEmail.Values.FirstOrDefault(u => u.NationalId == nationalId);
    public void Add(User user) => _byEmail.Add(user.Email, user);

    public void UpdatePasswordHash(Guid userId, string passwordHash) =>
        _byEmail.Values.Single(u => u.UserId == userId).PasswordHash = passwordHash;
    public List<User> GetNewestPatients(int count) =>
        _byEmail.Values.Where(u => u.Role == Role.Patient).OrderByDescending(u => u.CreatedAt).Take(count).ToList();
}
