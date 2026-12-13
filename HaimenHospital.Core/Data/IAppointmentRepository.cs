using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IAppointmentRepository
    {
        List<Appointment> GetForPatient(Guid patientId);
        List<Appointment> GetForDoctor(Guid doctorId);
        List<Appointment> GetFrom(DateTime from);
        void Add(Appointment appointment);
        void Update(Appointment appointment);

        // Appointments table stores IDs for both user roles, joining users here will get the names in the same query instead of running an extra query per card.
    }


}
