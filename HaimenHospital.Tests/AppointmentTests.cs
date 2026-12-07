using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class AppointmentTests
    {
        [Fact]
        public void Cancel_SetsStatusToCancelled()
        {
            var a = new Appointment();
            a.Cancel();
            Assert.Equal(AppointmentStatus.Cancelled, a.Status);
        }

        [Fact]
        public void Cancel_Throws_WhenAlreadyCompleted()
        {
            var a = new Appointment();
            a.Complete();
            Assert.Throws<InvalidOperationException>(() => a.Cancel());
        }

        [Fact]
        public void Reschedule_CahngesDateAndStatus()
        {
            var a = new Appointment { Date = new DateTime(2026, 12, 20, 10, 0, 0) };
            var newDate = new DateTime(2026, 12, 22, 14, 0, 0);
            a.Reschedule(newDate);
            Assert.Equal(newDate, a.Date);
            Assert.Equal(AppointmentStatus.Rescheduled, a.Status);
        }

        [Fact]
        public void Reschedule_Throws_WhenCancelled()
        {
            var a = new Appointment();
            a.Cancel();
            Assert.Throws<InvalidOperationException>(() => a.Reschedule(DateTime.Now.AddDays(1)));
        }
    }
}
