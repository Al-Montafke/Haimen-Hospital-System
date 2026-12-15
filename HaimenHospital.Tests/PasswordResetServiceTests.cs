using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class PasswordResetServiceTests
    {
        private readonly FakeUserRepository _users = new();
        private readonly FakeMailSender _mail = new();
        private readonly PasswordResetService _service;
        private readonly Patient _yusuf = new() { Email = "yusuf@haimen.test" };   // no password yet
        private static readonly DateTime Now = new(2026, 12, 15, 10, 0, 0);

        public PasswordResetServiceTests()
        {
            _users.Add(_yusuf);
            _service = new PasswordResetService(_users, _mail, new VerificationCodes());
        }

        // Asks for a code and reads it out of the email
        private string SendCode()
        {
            _service.SendCode(_yusuf.Email, Now);
            return _mail.LastCode();
        }

        [Fact]
        public void Reset_RightCode_SetsTheNewPasswordHashed()
        {
            var code = SendCode();

            _service.Reset(_yusuf.Email, code, "NewPass123", Now.AddMinutes(1));

            Assert.True(PasswordHasher.Verify("NewPass123", _yusuf.PasswordHash));
        }

        [Fact]
        public void Reset_WrongCode_ChangesNothing()
        {
            var wrong = SendCode() == "000000" ? "111111" : "000000";

            Assert.Throws<InvalidOperationException>(() => _service.Reset(_yusuf.Email, wrong, "NewPass123", Now));
            Assert.Empty(_yusuf.PasswordHash);
        }

        [Fact]
        public void Reset_ExpiredCode_ChangesNothing()
        {
            var code = SendCode();

            Assert.Throws<InvalidOperationException>(() =>
                _service.Reset(_yusuf.Email, code, "NewPass123", Now.AddMinutes(11)));
            Assert.Empty(_yusuf.PasswordHash);
        }

        [Fact]
        public void Reset_WeakPassword_IsRefused()
        {
            var code = SendCode();

            Assert.Throws<InvalidOperationException>(() => _service.Reset(_yusuf.Email, code, "password", Now));
            Assert.Empty(_yusuf.PasswordHash);
        }

        [Fact]
        public void SendCode_UnknownEmail_SendsNothingAndDoesNotComplain()
        {
            _service.SendCode("nobody@haimen.test", Now);

            Assert.Empty(_mail.Sent);
        }
    }
}
