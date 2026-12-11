using HaimenHospital.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Data
{
    public interface IDoctorRepository
    {
        List<Doctor> GetAll();
    }
}
