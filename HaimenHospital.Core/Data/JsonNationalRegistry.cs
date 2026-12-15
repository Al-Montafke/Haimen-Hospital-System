using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public class JsonNationalRegistry : INationalRegistry
    {
        private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };
        private readonly string _path;

        public JsonNationalRegistry(string? path = null) =>
            _path = path ?? Path.Combine(AppContext.BaseDirectory, "NationalRegistry.json");
    
        public RegistryRecord? Find(string nationalId)
        {
            try
            {
                var records = JsonSerializer.Deserialize<List<RegistryRecord>>(File.ReadAllText(_path), Options);
                return records?.FirstOrDefault(r => r.NationalId == nationalId.Trim());
            }
            catch (Exception ex) when (ex is IOException or JsonException)
            {
                throw new InvalidOperationException("The National Registry can't be read", ex);
            }
        }
    }

}
