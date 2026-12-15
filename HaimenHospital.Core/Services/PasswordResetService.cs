using HaimenHospital.Core.Data;

namespace HaimenHospital.Core.Services
{
    // "Forgot your password?": prove you can read the mailbox, then choose a new one
    public class PasswordResetService
    {
        private readonly IUserRepository _users;
        private readonly IMailSender _mail;
        private readonly VerificationCodes _codes;

        public PasswordResetService(IUserRepository users, IMailSender mail, VerificationCodes codes)
        {
            _users = users;
            _mail = mail;
            _codes = codes;
        }

        // Says nothing about whether the account exists: no error, no different answer
        public void SendCode(string email, DateTime now)
        {
            email = email.Trim();
            var code = _codes.Create(email, now);   // made either way, so both cases take about as long
            var user = _users.GetByEmail(email);
            if (user is null) return;

            _mail.Send(user.Email, "Your Haimen Hospital password code",
                $"Dear {user.Name},\n\nYour code is {code}. It works for 10 minutes.\n" +
                "If you didn't ask for it, ignore this email.");
        }

        public void Reset(string email, string code, string newPassword, DateTime now)
        {
            // Checked first, so a weak password doesn't use up the code
            if (!PasswordRules.IsStrong(newPassword))
                throw new InvalidOperationException(PasswordRules.Message);

            var user = _users.GetByEmail(email.Trim());
            if (user is null || !_codes.Use(email, code, now))
                throw new InvalidOperationException("That code is wrong or has expired");

            _users.UpdatePasswordHash(user.UserId, PasswordHasher.Hash(newPassword));
        }
    }
}
