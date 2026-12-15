using HaimenHospital.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Data
{
    // "goverment"'s data; look for one person by ID
    public interface INationalRegistry
    {
        RegistryRecord? Find(string nationalId); // RegistryRecord? means you either get a record or null if not found.
    }
}
