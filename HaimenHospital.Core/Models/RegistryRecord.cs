using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public record RegistryRecord(string NationalId, string Name, string Gender, DateOnly Birthday, string Ethnicity)
    {
        public Patient ToPatient(string email, string passwordHash) => new()
        {
            Name = Name,
            NationalId = NationalId,
            Gender = Gender,
            Birthday = Birthday,
            Ethnicity = Ethnicity,
            Email = email,
            PasswordHash = passwordHash,
        };
    }
}
