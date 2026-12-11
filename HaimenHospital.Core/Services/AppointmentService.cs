using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    public class AppointmentService
    {
        private readonly IAppointmentRepository _appointments;
        
        public AppointmentService(IAppointmentRepository appointments) => 
            _appointments = appointments;

        public List<Appointment> UpcomingForPatient(Guid patientId) =>
            _appointments.GetForPatient(patientId)
                .Where(a => a.Status is AppointmentStatus.Booked or 
                AppointmentStatus.Rescheduled)
                .ToList();

        public List<Appointment> UpcomingForDoctor(Guid doctorId) => 
            _appointments.GetForDoctor(doctorId)
                .Where(a => a.Status is AppointmentStatus.Booked or
                AppointmentStatus.Rescheduled)
                .ToList();
    }
}
