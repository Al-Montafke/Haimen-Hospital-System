using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests;

public class AuthServiceTests
{
    private readonly FakeUserRepository _repo = new();
    private readonly AuthService _auth;

    public AuthServiceTests()
    {
        _auth = new AuthService(_repo);
        _repo.Add(new Patient
        {
            Name = "Sara Ahmed",
            Email = "sara@haimen.test",
            NationalId = "2001-0130-0005",
            PasswordHash = PasswordHasher.Hash("Password123!")
        });
    }

    [Fact]
    public void Login_ReturnsTheUser_WithTheRightPassword()
    {
        User? user = _auth.Login("sara@haimen.test", "Password123!");
        Assert.NotNull(user);
        Assert.Equal("Sara Ahmed", user.Name);
    }

    [Fact]
    public void Login_IgnoresEmailCaseAndSpaces() =>
        Assert.NotNull(_auth.Login("  SARA@haimen.test ", "Password123!"));

    [Fact]
    public void Login_ReturnsNull_WithAWrongPassword() =>
        Assert.Null(_auth.Login("sara@haimen.test", "wrong"));

    [Fact]
    public void Login_ReturnsNull_ForAnUnknownEmail() =>
        Assert.Null(_auth.Login("nobody@haimen.test", "Password123!"));

    [Fact]
    public void Login_ReturnsNull_WhenNoPasswordIsSetYet()   // registered by reception, hasn't signed up
    {
        _repo.Add(new Patient { Email = "yusuf@haimen.test", NationalId = "1998-0917-0006" });
        Assert.Null(_auth.Login("yusuf@haimen.test", ""));
    }

    [Fact]
    public void SignUp_CreatesAPatient_WithAHashedPassword()
    {
        Patient p = _auth.SignUp("New Person", "new@haimen.test", "1990-0101-0007", "Secret123");

        Assert.Equal(Role.Patient, p.Role);
        Assert.NotEqual("Secret123", p.PasswordHash);                // never stored as plain text
        Assert.NotNull(_auth.Login("new@haimen.test", "Secret123")); // and they can log in straight away
    }

    [Fact]
    public void SignUp_Throws_WhenTheEmailIsTaken() =>
        Assert.Throws<InvalidOperationException>(() =>
            _auth.SignUp("Someone", "sara@haimen.test", "1990-0101-0008", "Secret123"));

    [Fact]
    public void SignUp_Throws_WhenTheNationalIdIsTaken() =>
        Assert.Throws<InvalidOperationException>(() =>
            _auth.SignUp("Someone", "other@haimen.test", "2001-0130-0005", "Secret123"));
}
