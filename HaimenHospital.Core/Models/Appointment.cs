using System;
using System.Collections.Generic;
using System.Text;

namespace HaimenHospital.Core.Models
{
    public class Appointment
    {
        public string DoctorName { get; set; } = "";
        public string PatientName { get; set; } = "";
        public Guid AppointmentId { get; set; } = Guid.NewGuid();
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid? BookedByReceptionistId { get; set; } // Stays null for when a patient books
        public DateTime Date { get; set; }
        public string Reason { get; set; } = "";
        public DateTime BookedAt { get; set; } = DateTime.Now;
        public AppointmentStatus Status { get; internal set; } = AppointmentStatus.Booked;

        // The number printed on the card, e.g. APT-3F2A
        public string Number => "APT-" + AppointmentId.ToString()[..4].ToUpper();

        // Cancelling asks for this number (A1 design, Figure 11). Capitals and stray spaces don't matter
        public bool NumberMatches(string typed) =>
            string.Equals(typed.Trim(), Number, StringComparison.OrdinalIgnoreCase);

        public void Cancel()
        {
            if (Status == AppointmentStatus.Completed)
                throw new InvalidOperationException("A completed appointment can't be cancelled");
            Status = AppointmentStatus.Cancelled;
        }

        public void Reschedule(DateTime newDate)
        {
            if (Status is AppointmentStatus.Cancelled or AppointmentStatus.Completed)
                throw new InvalidOperationException($"A {Status} appointment can't be rescheduled.");
            Date = newDate;
            Status = AppointmentStatus.Rescheduled;
        }

        public void Complete() => Status = AppointmentStatus.Completed;

    }
}
