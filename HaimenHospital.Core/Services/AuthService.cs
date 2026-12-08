using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services;

public class AuthService
{
    private readonly IUserRepository _users;

    // The repository is passed in, so tests can hand it a fake instead of the real database
    public AuthService(IUserRepository users) => _users = users;

    // The user if email and password match, otherwise null.
    // Same answer for "no such email" and "wrong password", so the screen can't reveal which emails exist.
    public User? Login(string email, string password)
    {
        User? user = _users.GetByEmail(email.Trim());
        if (user is null || string.IsNullOrEmpty(user.PasswordHash)) return null;
        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public Patient SignUp(string name, string email, string nationalId, string password)
    {
        email = email.Trim();
        nationalId = nationalId.Trim();

        if (_users.EmailExists(email))
            throw new InvalidOperationException("An account with this email already exists.");
        if (_users.NationalIdExists(nationalId))
            throw new InvalidOperationException("An account with this National ID already exists.");

        var patient = new Patient
        {
            Name = name.Trim(),
            Email = email,
            NationalId = nationalId,
            PasswordHash = PasswordHasher.Hash(password)
        };
        _users.Add(patient);
        return patient;
    }
}
