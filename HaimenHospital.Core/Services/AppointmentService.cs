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

        private static readonly TimeSpan SlotLength = TimeSpan.FromMinutes(30);
        public List<DateTime> FreeSlots(Doctor doctor, DateTime date, DateTime now)
        {
            var taken = _appointments.GetForDoctor(doctor.UserId)
                .Where(a => a.Date.Date == date.Date && a.Status is AppointmentStatus.Booked or AppointmentStatus.Rescheduled)
                .Select(a => a.Date)
                .ToHashSet();

            var slots = new List<DateTime>();
            foreach (var hours in doctor.Schedule.Where(h => h.Day == date.DayOfWeek))
            {
                for (var t = hours.Start.ToTimeSpan(); t + SlotLength <= hours.End.ToTimeSpan(); t += SlotLength)
                {
                    var slot = date.Date + t;
                    if (slot > now && !taken.Contains(slot))
                        slots.Add(slot);
                }
            }
            return slots;
        }

        public Appointment Book(Guid patientId, Doctor doctor, DateTime slot, string reason, DateTime now, Guid? bookedBy = null)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("Tell us the reaosn for the visit");

            if (!FreeSlots(doctor, slot, now).Contains(slot))
                throw new InvalidOperationException("That time is no longer free. Please pick another");

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctor.UserId,
                Date = slot,
                Reason = reason.Trim(),
                BookedAt = now,
                BookedByReceptionistId = bookedBy,
            };

            _appointments.Add(appointment);
            return appointment;
        }

        public void Cancel(Appointment appointment)
        {
            appointment.Cancel();

            _appointments.Update(appointment);
        }

        // The desk marks a visit finished once the patient confirms it (A1 design, Reception behaviour)
        public void Complete(Appointment appointment, DateTime now)
        {
            if (appointment.Status is not (AppointmentStatus.Booked or AppointmentStatus.Rescheduled))
                throw new InvalidOperationException("Only a booked visit can be completed");
            if (appointment.Date > now)
                throw new InvalidOperationException("A visit can be completed once it has started");

            appointment.Complete();
            _appointments.Update(appointment);
        }

        public void Reschedule(Appointment appointment, Doctor doctor, DateTime newSlot, DateTime now)
        {
            if (!FreeSlots(doctor, newSlot, now).Contains(newSlot))
                throw new InvalidOperationException("That time is no longer free. Please pick another.");

            appointment.Reschedule(newSlot);
            _appointments.Update(appointment);
        }

        public List<Appointment> CompletedForPatient(Guid patientId, DateTime now) =>
            _appointments.GetForPatient(patientId)
                .Where(a => a.Status == AppointmentStatus.Completed && a.Date >= now.AddDays(-30))
                .OrderByDescending(a => a.Date)
                .ToList();

        public List<Appointment> UpcomingFrom(DateTime now) =>
            _appointments.GetFrom(now)
                .Where(a => a.Status is AppointmentStatus.Booked or AppointmentStatus.Rescheduled)
                .ToList();
    }
}
