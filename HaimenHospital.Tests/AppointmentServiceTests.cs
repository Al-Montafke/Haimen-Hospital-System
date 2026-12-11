using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Tests
{
    public class AppointmentServiceTests
    {
        private readonly FakeAppointmentRepository _repo = new();
        private readonly AppointmentService _service;
        private readonly Guid _sara = Guid.NewGuid();
        private readonly Guid _doctor = Guid.NewGuid();

        public AppointmentServiceTests() => _service = new AppointmentService(_repo);

        [Fact]
        public void UpcomingForPatient_LeavesOutCancelledAndCompleted()
        {
            var booked = new Appointment { PatientId = _sara, Date = new DateTime(2026, 12, 14, 10, 0, 0) };
            var cancelled = new Appointment { PatientId = _sara, Date = new DateTime(2026, 12, 15, 9, 0, 0) };
            var completed = new Appointment {  PatientId = _sara, Date = new DateTime(2026, 11, 30, 9, 0, 0) };

            completed.Complete();
            cancelled.Cancel();
            _repo.Items.AddRange(new[] { booked, cancelled, completed });

            var result = _service.UpcomingForPatient(_sara);

            Assert.Single(result);
            Assert.Equal(booked.AppointmentId, result[0].AppointmentId);
        }

        [Fact]
        public void UpcomingForPatient_OnlyReturnsThatPatientsAppointments()
        {
            _repo.Items.Add(new Appointment { PatientId = _sara });
            _repo.Items.Add(new Appointment { PatientId = Guid.NewGuid() });

            Assert.Single(_service.UpcomingForPatient(_sara));
        }

        [Fact]
        public void UpcomingForDoctor_OnlyReturnsAppointmentsWithTheDoctorId()
        {
            _repo.Items.Add(new Appointment { DoctorId = _doctor });
            _repo.Items.Add(new Appointment { DoctorId = Guid.NewGuid() });

            Assert.Single(_service.UpcomingForDoctor(_doctor));
            
        }
    }
}
