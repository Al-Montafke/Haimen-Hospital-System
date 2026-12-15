using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    public class RegistrationService
    {
        private readonly IUserRepository _users;
        private readonly INationalRegistry _registry;
        private readonly IMailSender _mail;
        private readonly VerificationCodes _codes;

        public RegistrationService(IUserRepository users, INationalRegistry registry, IMailSender mail, VerificationCodes codes)
        {
            _users = users;
            _registry = registry;
            _mail = mail;
            _codes = codes;
        }

        public RegistryRecord? Find(string nationalId) => _registry.Find(nationalId.Trim());

        // Check if the account exists before anything sees it
        public bool HasAccount(string nationalId) => _users.NationalIdExists(nationalId.Trim());

        public List<User> RecentPatients() => _users.GetNewestPatients(8);

        public void SendCode(string nationalId, string email, DateTime now)
        {
            var record = CheckNewPatient(nationalId, email);
            var code = _codes.Create(email, now);
            _mail.Send(email.Trim(), "Your Haimen Hospital verification code",
                $"Dear {record.Name}.\n\nYour code is {code}. Read it to the receptionist. It works for 10 minutes.");
        }

        public Patient Register(string nationalId, string email, string code, DateTime now)
        {
            var record = CheckNewPatient(nationalId, email);
            if (!_codes.Use(email, code, now))
                throw new InvalidOperationException("That code is wrong or has expired");

            var unusable = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            var patient = record.ToPatient(email.Trim(), PasswordHasher.Hash(unusable));
            _users.Add(patient);

            _mail.Send(patient.Email, "You are registered at Haimen Hospital",
                $"Dear {patient.Name}.\n\nYour account is ready. To choose your password, press " +
                "\"Forgot your password?\" on the sign-in screen.");
            return patient;
        }

        private RegistryRecord CheckNewPatient(string nationalId, string email)
        {
            var record = Find(nationalId)
                ?? throw new InvalidOperationException("Not in the National Registry");
            if (_users.NationalIdExists(record.NationalId))
                throw new InvalidOperationException("An account with this National ID already exists.");
            if (_users.EmailExists(email.Trim()))
                throw new InvalidOperationException("An account with this email already exists.");
            return record;
        }
    }
}
