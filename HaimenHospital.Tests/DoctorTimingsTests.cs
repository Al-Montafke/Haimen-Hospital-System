using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class DoctorTimingsTests
    {
        private readonly FakeAppointmentRepository _appointments = new();
        private readonly AppointmentService _service;
        private static readonly DateTime Monday = new(2026, 12, 14);

        public DoctorTimingsTests() => _service = new AppointmentService(_appointments);

        // A doctor working one shift on one day
        private static Doctor Working(string name, DayOfWeek day, int from, int to)
        {
            var doctor = new Doctor { Name = name };
            doctor.Schedule.Add(new WorkingHours(day, new TimeOnly(from, 0), new TimeOnly(to, 0)));
            return doctor;
        }

        [Fact]
        public void OnDuty_EarliestStartFirst_AndLeavesOutDaysOff()
        {
            var late = Working("Dr Amina", DayOfWeek.Monday, 11, 17);
            var early = Working("Dr Omar", DayOfWeek.Monday, 8, 16);
            var off = Working("Dr Zed", DayOfWeek.Tuesday, 7, 12);

            var result = AppointmentService.OnDuty(new[] { late, early, off }, DayOfWeek.Monday);

            Assert.Equal(new[] { early, late }, result);
        }

        [Fact]
        public void SearchDoctors_MatchesPartOfTheName_IgnoringCapitals()
        {
            var amina = Working("Dr Amina Saleh", DayOfWeek.Monday, 9, 13);
            var omar = Working("Dr Omar Farouk", DayOfWeek.Monday, 8, 16);

            var result = AppointmentService.SearchDoctors(new[] { amina, omar }, " SALEH ", DoctorOrder.Name, DayOfWeek.Monday);

            Assert.Equal(new[] { amina }, result);
        }

        [Fact]
        public void SearchDoctors_WorkingToday_PutsDaysOffLast()
        {
            var off = Working("Dr Amina", DayOfWeek.Tuesday, 9, 13);
            var working = Working("Dr Omar", DayOfWeek.Monday, 8, 16);

            var result = AppointmentService.SearchDoctors(new[] { off, working }, "", DoctorOrder.WorkingToday, DayOfWeek.Monday);

            Assert.Equal(new[] { working, off }, result);
        }

        [Fact]
        public void WeeklyHours_ListsEachWorkingDayWithAllItsShifts()
        {
            var doctor = Working("Dr Amina", DayOfWeek.Wednesday, 9, 13);
            doctor.Schedule.Add(new WorkingHours(DayOfWeek.Monday, new TimeOnly(14, 0), new TimeOnly(17, 0)));
            doctor.Schedule.Add(new WorkingHours(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(13, 0)));

            Assert.Equal("Mon 09:00-13:00, 14:00-17:00; Wed 09:00-13:00", AppointmentService.WeeklyHours(doctor));
        }

        [Fact]
        public void WeekFor_CountsBookedAndFreeSlotsForSevenDays()
        {
            var doctor = Working("Dr Omar", DayOfWeek.Monday, 9, 11);   // four half hour slots
            var booked = new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(9) };
            var cancelled = new Appointment { DoctorId = doctor.UserId, Date = Monday.AddHours(10) };
            cancelled.Cancel();
            _appointments.Items.AddRange(new[] { booked, cancelled });

            var week = _service.WeekFor(doctor, Monday.AddHours(8));

            Assert.Equal(7, week.Count);
            Assert.Equal(new TimetableRow(Monday, "09:00-11:00", 1, 3), week[0]);
            Assert.Equal(new TimetableRow(Monday.AddDays(1), "", 0, 0), week[1]);
        }
    }
}
