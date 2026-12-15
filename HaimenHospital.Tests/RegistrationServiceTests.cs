using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class RegistrationServiceTests
    {
        private readonly FakeUserRepository _users = new();
        private readonly FakeNationalRegistry _registry = new();
        private readonly FakeMailSender _mail = new();
        private readonly RegistrationService _service;
        private static readonly DateTime Now = new(2026, 12, 15, 10, 0, 0);
        private const string Id = "1995-0412-0007";
        private const string Email = "mariam@haimen.test";

        public RegistrationServiceTests()
        {
            _registry.Add(Id, "Mariam Al Nuaimi");
            _service = new RegistrationService(_users, _registry, _mail, new VerificationCodes());
        }

        [Fact]
        public void SendCode_IdNotInTheRegistry_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _service.SendCode("1111-1111-1111", Email, Now));
            Assert.Empty(_mail.Sent);
        }

        [Fact]
        public void SendCode_PersonAlreadyHasAnAccount_Throws()
        {
            _users.Add(new Patient { NationalId = Id, Email = "old@haimen.test" });

            Assert.Throws<InvalidOperationException>(() => _service.SendCode(Id, Email, Now));
            Assert.Empty(_mail.Sent);
        }

        [Fact]
        public void Register_RightCode_CreatesThePatientAndSendsConfirmation()
        {
            _service.SendCode(Id, Email, Now);

            _service.Register(Id, Email, _mail.LastCode(), Now.AddMinutes(2));

            var saved = _users.GetByEmail(Email)!;
            Assert.Equal(Role.Patient, saved.Role);
            Assert.Equal("Mariam Al Nuaimi", saved.Name);        // from the registry
            Assert.NotEmpty(saved.PasswordHash);
            Assert.Equal(2, _mail.Sent.Count);                   // the code, then the confirmation
            Assert.Equal(Email, _mail.Sent[1].To);
        }

        [Fact]
        public void Register_WrongCode_SavesNothing()
        {
            _service.SendCode(Id, Email, Now);
            var wrong = _mail.LastCode() == "000000" ? "111111" : "000000";

            Assert.Throws<InvalidOperationException>(() => _service.Register(Id, Email, wrong, Now));
            Assert.False(_users.EmailExists(Email));
        }
    }
}
