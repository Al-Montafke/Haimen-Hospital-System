using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly INationalRegistry _registry;

    // Both users and their registry are passed to tests can hand fakes instead of database ones.
    public AuthService(IUserRepository users, INationalRegistry registry)
    {
        _users = users;
        _registry = registry;
    }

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

        var record = _registry.Find(nationalId)
            ?? throw new InvalidOperationException("No one with that National ID is in the National Registry");

        // The typed name is not saved; the registry's details are, so the account matches the person's ID
        var patient = record.ToPatient(email, PasswordHasher.Hash(password));


        _users.Add(patient);
        return patient;
    }
}
