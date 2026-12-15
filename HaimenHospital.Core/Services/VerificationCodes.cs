using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Core.Services
{
    // Six--digit codes that verify someone's permission to read the mailbox. Saved as hash in the memory.
    public class VerificationCodes
    {
        private static readonly TimeSpan LifeTime = TimeSpan.FromMinutes(10);
        private const int MaxTries = 5;

        private record Pending(string Hash, DateTime Expires, int TriesLeft);

        // One code per email address
        private readonly Dictionary<string, Pending> _pending = new(StringComparer.OrdinalIgnoreCase);

        // Returns the code after creating it. a new code replaces the old one.
        public string Create(string email, DateTime now)
        {
            string code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");
            _pending[email.Trim()] = new Pending(PasswordHasher.Hash(code), now + LifeTime, MaxTries);
            return code;
        }

        // Allows code usage one time if it's correct.
        public bool Use(string email, string code, DateTime now)
        {
            email = email.Trim();
            if (!_pending.TryGetValue(email, out var pending)) return false;

            if (now < pending.Expires && PasswordHasher.Verify(code.Trim(), pending.Hash))
            {
                _pending.Remove(email);
                return true;
            }

            // Too many wrong guess or expired code attempts throws it away;
            if (now >= pending.Expires || pending.TriesLeft == 1) _pending.Remove(email);
            else _pending[email] = pending with { TriesLeft = pending.TriesLeft - 1 };
            return false;
        }
    }
}
