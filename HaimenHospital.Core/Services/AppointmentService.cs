using System;
using System.Collections.Generic;
using System.Text;
using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    // One day of a doctor's week on the Doctor timings page
    public record TimetableRow(DateTime Date, string Hours, int Booked, int Free);

    // The ways the Doctor timings page can sort, in the same order as its drop-down
    public enum DoctorOrder { Name, Speciality, Experience, WorkingToday }

    public class AppointmentService
    {
        private readonly IAppointmentRepository _appointments;

        public AppointmentService(IAppointmentRepository appointments) =>
            _appointments = appointments;

        // Booked or moved visits from "from" on (the screens pass the start of today, so a visit
        // running now stays listed until the desk completes it). No "from" = every open visit
        public List<Appointment> UpcomingForPatient(Guid patientId, DateTime? from = null) =>
            _appointments.GetForPatient(patientId)
                .Where(a => a.Status is AppointmentStatus.Booked or AppointmentStatus.Rescheduled)
                .Where(a => a.Date >= (from ?? DateTime.MinValue))
                .ToList();

        public List<Appointment> UpcomingForDoctor(Guid doctorId, DateTime? from = null) =>
            _appointments.GetForDoctor(doctorId)
                .Where(a => a.Status is AppointmentStatus.Booked or AppointmentStatus.Rescheduled)
                .Where(a => a.Date >= (from ?? DateTime.MinValue))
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

        // When the doctor starts on that day, or null on a day off
        private static TimeOnly? StartOn(Doctor doctor, DayOfWeek day) =>
            doctor.Schedule.Where(h => h.Day == day).Select(h => (TimeOnly?)h.Start).Min();

        // Doctors working on that day, earliest start first (A1 design, Figure 30)
        public static List<Doctor> OnDuty(IEnumerable<Doctor> doctors, DayOfWeek day) =>
            doctors.Where(d => StartOn(d, day) != null)
                .OrderBy(d => StartOn(d, day))
                .ToList();

        // Doctor timings: keep the names that contain the search text, then sort
        public static List<Doctor> SearchDoctors(IEnumerable<Doctor> doctors, string name, DoctorOrder order, DayOfWeek today)
        {
            var found = doctors
                .Where(d => d.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(d => d.Name);

            return order switch
            {
                DoctorOrder.Speciality => found.OrderBy(d => d.Speciality).ToList(),
                DoctorOrder.Experience => found.OrderByDescending(d => d.ExperienceYears).ToList(),
                DoctorOrder.WorkingToday => found.OrderBy(d => StartOn(d, today) ?? TimeOnly.MaxValue).ToList(),
                _ => found.ToList(),
            };
        }

        // "09:00-13:00, 14:00-17:00", or "" on a day off
        public static string HoursOn(Doctor doctor, DayOfWeek day) =>
            string.Join(", ", doctor.Schedule.Where(h => h.Day == day)
                .OrderBy(h => h.Start)
                .Select(h => $"{h.Start:HH:mm}-{h.End:HH:mm}"));

        // "Mon 09:00-13:00; Wed 09:00-13:00"
        public static string WeeklyHours(Doctor doctor) =>
            string.Join("; ", doctor.Schedule.Select(h => h.Day).Distinct()
                .Order()
                .Select(day => $"{day.ToString()[..3]} {HoursOn(doctor, day)}"));

        // Today and the six days after it, matching the day cards above the list
        public List<TimetableRow> WeekFor(Doctor doctor, DateTime now)
        {
            var visits = _appointments.GetForDoctor(doctor.UserId)
                .Where(a => a.Status != AppointmentStatus.Cancelled)
                .ToList();

            return Enumerable.Range(0, 7)
                .Select(i => now.Date.AddDays(i))
                .Select(date => new TimetableRow(
                    date,
                    HoursOn(doctor, date.DayOfWeek),
                    visits.Count(a => a.Date.Date == date),
                    FreeSlots(doctor, date, now).Count))
                .ToList();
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
