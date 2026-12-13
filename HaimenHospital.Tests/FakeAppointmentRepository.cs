using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Tests
{
    public class FakeAppointmentRepository : IAppointmentRepository
    {
        public List<Appointment> Items { get; } = new();

        public List<Appointment> GetForPatient(Guid patientId) =>
            Items.Where(a => a.PatientId == patientId).OrderBy(a => a.Date).ToList();

        public List<Appointment> GetForDoctor(Guid doctorId) =>
            Items.Where(a => a.DoctorId == doctorId).OrderBy(a => a.Date).ToList();

        public List<Appointment> GetFrom(DateTime from) =>
            Items.Where(a => a.Date >= from).OrderBy(a => a.Date).ToList();
        
        public void Add(Appointment appointment) => Items.Add(appointment);

        public void Update(Appointment appointment)
        {
            var i = Items.FindIndex(a => a.AppointmentId == appointment.AppointmentId);
            Items[i] = appointment;
        }
    }

}
