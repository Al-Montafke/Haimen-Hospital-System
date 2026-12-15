using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class FakeNationalRegistry : INationalRegistry
    {
        private readonly Dictionary<string, RegistryRecord> _records = new();

        public void Add(string nationalId, string name) =>
            _records[nationalId] = new RegistryRecord(nationalId, name, "Female", new DateOnly(1990, 1, 1), "Emirati");

        public RegistryRecord? Find(string nationalId) => _records.GetValueOrDefault(nationalId);
    }
}
