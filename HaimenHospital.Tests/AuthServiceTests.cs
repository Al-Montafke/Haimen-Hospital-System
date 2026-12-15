using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests;

public class AuthServiceTests
{
    private readonly FakeUserRepository _repo = new();
    private readonly FakeNationalRegistry _registry = new();
    private readonly AuthService _auth;

    public AuthServiceTests()
    {
        _auth = new AuthService(_repo, _registry);
        _registry.Add("1990-0101-0007", "New Person");
        _registry.Add("1990-0101-0008", "Someone Else");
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

    [Fact]
    public void SignUp_Throws_WhenTheIdIsNotInTheRegistry()
    {
        Assert.Throws<InvalidOperationException>(() =>
            _auth.SignUp("Nobody", "nobody@haimen.test", "1111-1111-1111", "Secret123"));
        Assert.False(_repo.EmailExists("nobody@haimen.test"));   // nothing was saved
    }

    [Fact]
    public void SignUp_TakesTheDetailsFromTheRegistry()
    {
        Patient p = _auth.SignUp("nick name", "new@haimen.test", "1990-0101-0007", "Secret123");

        Assert.Equal("New Person", p.Name);                      // the registry wins over what was typed
        Assert.Equal(new DateOnly(1990, 1, 1), p.Birthday);
        Assert.Equal("Female", p.Gender);
    }
}
