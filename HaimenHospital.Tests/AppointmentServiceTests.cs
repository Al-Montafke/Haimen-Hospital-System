using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace HaimenHospital.Tests
{
    public class AppointmentServiceTests
    {
        private readonly FakeAppointmentRepository _repo = new();
        private readonly AppointmentService _service;
        private readonly Guid _sara = Guid.NewGuid();
        private readonly Guid _doctor = Guid.NewGuid();
        private static readonly DateTime Monday = new(2026, 12, 14);
        private static readonly DateTime LongBefore = new(2026, 12, 1);

        private static Doctor DoctorWorkingMonday9To10()
        {
            var doctor = new Doctor();
            doctor.Schedule.Add(new WorkingHours(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(10, 0)));
            return doctor; 
        }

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
        public void UpcomingForPatient_FromToday_LeavesOutEarlierDays()
        {
            var today = new DateTime(2026, 12, 15);
            var yesterday = new Appointment { PatientId = _sara, Date = today.AddDays(-1).AddHours(10) };
            var thisMorning = new Appointment { PatientId = _sara, Date = today.AddHours(9) };
            _repo.Items.AddRange(new[] { yesterday, thisMorning });

            Assert.Equal(new[] { thisMorning }, _service.UpcomingForPatient(_sara, today));
        }

        [Fact]
        public void UpcomingForDoctor_OnlyReturnsAppointmentsWithTheDoctorId()
        {
            _repo.Items.Add(new Appointment { DoctorId = _doctor });
            _repo.Items.Add(new Appointment { DoctorId = Guid.NewGuid() });

            Assert.Single(_service.UpcomingForDoctor(_doctor));
            
        }

        [Fact]
        public void FreeSlots_SplitsWorkingHoursIntoHalfHours()
        {
            var slots = _service.FreeSlots(DoctorWorkingMonday9To10(), Monday, LongBefore);
            Assert.Equal(new[] { Monday.AddHours(9), Monday.AddHours(9.5) }, slots);
        }

        [Fact]
        public void FreeSlots_LeavesOutBookedSlots()
        {
            var doctor = DoctorWorkingMonday9To10();
            _repo.Items.Add(new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(9) });
            Assert.Equal(new[] { Monday.AddHours(9.5) }, _service.FreeSlots(doctor, Monday, LongBefore));
        }

        [Fact]

        public void FreeSlots_CancelledAppointmentFreesTheSlot()
        {
            var doctor = DoctorWorkingMonday9To10();
            var cancelled = new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(9) };
            cancelled.Cancel();
            _repo.Items.Add(cancelled);

            Assert.Equal(2, _service.FreeSlots(doctor, Monday, LongBefore).Count);
        }

        [Fact]
        public void FreeSLots_LeavesOutTimesAlreadyPassed()
        {
            var now = Monday.AddHours(9).AddMinutes(10);
            Assert.Equal(new[] { Monday.AddHours(9.5) }, _service.FreeSlots(DoctorWorkingMonday9To10(), Monday, now));
        }

        [Fact]
        public void FreeSLots_DayOffHasNoSlots()
        {
            Assert.Empty(_service.FreeSlots(DoctorWorkingMonday9To10(), Monday.AddDays(1), LongBefore));
        }

        [Fact]
        public void Book_SavesTheAppointment()
        {
            var doctor = DoctorWorkingMonday9To10();
            var booked = _service.Book(_sara, doctor, Monday.AddHours(9), "Check-up", LongBefore);

            var saved = Assert.Single(_repo.Items);
            Assert.Equal(booked.AppointmentId, saved.AppointmentId);
            Assert.Equal(doctor.UserId, saved.DoctorId);
            Assert.Equal(AppointmentStatus.Booked, saved.Status);
        }

        [Fact]
        public void Book_RefuseATakenSlot()
        {
            var doctor = DoctorWorkingMonday9To10();
            _service.Book(_sara, doctor, Monday.AddHours(9), "First", LongBefore);

            Assert.Throws<InvalidOperationException>(() =>
                _service.Book(Guid.NewGuid(), doctor, Monday.AddHours(9), "Second", LongBefore));
            Assert.Single(_repo.Items);
        }

        [Fact]
        public void Book_RefusesATimeOutsideWorkingHours()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _service.Book(_sara, DoctorWorkingMonday9To10(), Monday.AddHours(11), "Check-up", LongBefore));
        }

        [Fact]
        public void Book_RefusesATimeThatHasPassed()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _service.Book(_sara, DoctorWorkingMonday9To10(), Monday.AddHours(9), "Check-up", Monday.AddHours(12)));
        }

        [Fact]
        public void Book_RefusesAnEmptyReason()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _service.Book(_sara, DoctorWorkingMonday9To10(), Monday.AddHours(9), "    ", LongBefore));
            Assert.Empty(_repo.Items);
        }

        [Fact]
        public void Cancel_BookedAppointment_SavesCancelled()
        {
            var doctor = DoctorWorkingMonday9To10();
            var cancelled = new Appointment { PatientId = _sara, Date = Monday.AddHours(9) };
            _repo.Items.Add(cancelled);

            _service.Cancel(cancelled);
            Assert.Equal(AppointmentStatus.Cancelled, _repo.Items[0].Status);
        }

        [Fact]
        public void Cancel_CompletedAppointment_Throws()
        {
            var doctor = DoctorWorkingMonday9To10();
            var completed = new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(10) };

            completed.Complete();
            _repo.Items.Add(completed);

            Assert.Throws<InvalidOperationException>(() => _service.Cancel(completed));
            Assert.Equal(AppointmentStatus.Completed, completed.Status);
        }

        [Fact]
        public void Complete_StartedVisit_SavesCompleted()
        {
            var visit = new Appointment { PatientId = _sara, Date = Monday.AddHours(9) };
            _repo.Items.Add(visit);

            _service.Complete(visit, Monday.AddHours(9).AddMinutes(20));

            Assert.Equal(AppointmentStatus.Completed, _repo.Items[0].Status);
        }

        [Fact]
        public void Complete_VisitNotStartedYet_Throws()
        {
            var visit = new Appointment { PatientId = _sara, Date = Monday.AddHours(9) };
            _repo.Items.Add(visit);

            Assert.Throws<InvalidOperationException>(() => _service.Complete(visit, Monday.AddHours(8)));
            Assert.Equal(AppointmentStatus.Booked, visit.Status);
        }

        [Fact]
        public void Reschedule_ToTakenSlot_Throws()
        {
            var doctor = DoctorWorkingMonday9To10();
            var first = new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(9) };
            var second = new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(9.5) };

            _repo.Items.AddRange(new[] { first, second });

            Assert.Throws<InvalidOperationException>(() =>
                _service.Reschedule(first, doctor, Monday.AddHours(9.5), LongBefore));
        }

        [Fact]

        public void Reschedule_ToFreeSlot_MovesDateAndStatus()
        {

            var doc = DoctorWorkingMonday9To10();
            var appointment = new Appointment { DoctorId = doc.UserId, Date = Monday.AddHours(9) };

            _repo.Items.Add(appointment);

            _service.Reschedule(appointment, doc, Monday.AddHours(9.5), LongBefore);

            Assert.Equal(Monday.AddHours(9.5), appointment.Date);
            Assert.Equal(AppointmentStatus.Rescheduled, appointment.Status);
        }

        [Fact]
        public void UpcomingFrom_LeavesOutPastAndCancelled()
        {
            var now = new DateTime(2026, 12, 14, 9, 0, 0);
            var past = new Appointment { PatientId = _sara, Date = now.AddHours(-1) };

            var cancelled = new Appointment { PatientId = _sara, Date = now.AddHours(2) };
            var upcoming = new Appointment { PatientId = _sara, Date = now.AddHours(1) };

            cancelled.Cancel();
            _repo.Items.AddRange(new[] { past, cancelled, upcoming });

            var result = _service.UpcomingFrom(now);

            Assert.Single(result);
            Assert.Equal(upcoming.AppointmentId, result[0].AppointmentId);
        }

        [Fact]
        public void Book_ByReceptionist_RecordsWhoBooked()
        {
            var marta = Guid.NewGuid();
            var now = new DateTime(2026, 12, 14, 9, 0, 0);

            var booked = _service.Book(_sara, DoctorWorkingMonday9To10(), Monday.AddHours(9), "Fever", LongBefore, marta);

            Assert.Equal(_sara, booked.PatientId);
            Assert.Equal(marta, booked.BookedByReceptionistId);
        }

        [Fact]
        public void Book_ByPatient_LeavesBookedByEmpty()
        {
            var booking = _service.Book(_sara, DoctorWorkingMonday9To10(), Monday.AddHours(9), "Broken leg", LongBefore);

            Assert.Null(booking.BookedByReceptionistId);
        }

        [Fact]
        public void CompletedForPatient_OnlyTheLast30Days()
        {
            var now = new DateTime(2026, 12, 13, 12, 0, 0);
            var recent = new Appointment { PatientId = _sara, Date = new DateTime(2026, 11, 30, 9, 0, 0) };
            var old = new Appointment { PatientId = _sara, Date = new DateTime(2026, 10, 1, 9, 0, 0) };
            var booked = new Appointment { PatientId = _sara, Date = new DateTime(2026, 12, 14, 9, 0, 0) };
            recent.Complete();
            old.Complete();
            _repo.Items.AddRange(new[] { recent, old, booked });

            var result = _service.CompletedForPatient(_sara, now);

            Assert.Single(result);
            Assert.Equal(recent.AppointmentId, result[0].AppointmentId);
        }
    }
}
