namespace Haimen_Hospital_System
{
    /// <summary>
    /// Example content for the cards and lists. The Designer files only carry a neutral default; each view calls
    /// these helpers after InitializeComponent() so every card shows something different and believable.
    /// </summary>
    internal static class ExampleData
    {
        public sealed record Appointment(string No, string Person, string When, string Booked, string Status,
            string Reason, string Day, string Month);

        public sealed record Record(Guid Id, Guid DoctorId, string Date, string Diagnoses, string Prescription);

        public static readonly Appointment[] PatientAppointments =
        {
            new("APT-1042", "Dr. Samir Haddad", "13 Nov 2026, 10:30", "02 Nov 2026", "Booked", "Annual health check-up", "13", "NOV"),
            new("APT-1057", "Dr. Elena Rostova", "19 Nov 2026, 14:15", "06 Nov 2026", "Confirmed", "Blood pressure follow-up", "19", "NOV"),
            new("APT-1071", "Dr. Julian Mercer", "27 Nov 2026, 09:00", "09 Nov 2026", "Booked", "Routine skin check", "27", "NOV"),
        };

        public static readonly Appointment[] DoctorAppointments =
        {
            new("APT-2031", "Priya Nair", "11 Nov 2026, 14:30", "04 Nov 2026", "Confirmed", "Asthma follow-up", "11", "NOV"),
            new("APT-2036", "Tomas Berg", "11 Nov 2026, 16:00", "07 Nov 2026", "Booked", "Blood pressure review", "11", "NOV"),
        };

        public static readonly Appointment[] FrontDeskAppointments =
        {
            new("APT-3012", "Dr. Drake Remoray", "11 Nov 2026, 11:15", "09 Nov 2026", "Booked", "Wound dressing check", "11", "NOV"),
            new("APT-3015", "Dr. Marcus Vance", "11 Nov 2026, 15:45", "10 Nov 2026", "Confirmed", "Migraine consultation", "11", "NOV"),
        };

        public static readonly Record[] Records =
        {
            new(Guid.Parse("3f2a9c1e-7b4d-4e8a-9c15-2d6e0b8f41aa"), Guid.Parse("9b61d0a4-35c2-4f07-8e1b-70a5c3d9e2f6"),
                "03 Nov 2026", "Asthma review", "Salbutamol inhaler"),
            new(Guid.Parse("c81e5d27-0a93-4b6f-b3d2-5e47a19f6c08"), Guid.Parse("2d47f8b3-91ea-4c05-a6d8-13b9e07c5a41"),
                "21 Oct 2026", "Seasonal allergic rhinitis", "Cetirizine 10 mg daily"),
            new(Guid.Parse("7a04b6f9-e2c1-4d83-8f5a-96c3d1e08b72"), Guid.Parse("e5c90a17-6d3b-48f2-9a04-b72f1c8d3e59"),
                "08 Sep 2026", "Mild iron deficiency", "Ferrous sulfate, 12 weeks"),
            new(Guid.Parse("b5d3e108-4f7a-4296-a1c8-0e9b72d6f354"), Guid.Parse("9b61d0a4-35c2-4f07-8e1b-70a5c3d9e2f6"),
                "14 Jul 2026", "Lower back strain", "Physiotherapy and ibuprofen"),
        };

        public static void Fill(AppointmentCardView card, Appointment a, string personCaption = "Doctor")
        {
            card.AppointmentNo = a.No;
            card.PersonCaption = personCaption;
            card.PersonName = a.Person;
            card.VisitDate = a.When;
            card.BookedAt = a.Booked;
            card.Status = a.Status;
            card.Reason = a.Reason;
            card.BadgeDay = a.Day;
            card.BadgeMonth = a.Month;
        }

        public static void Fill(RecordCardView card, Record r)
        {
            card.RecordId = r.Id;
            card.DoctorId = r.DoctorId;
            card.RecordDate = r.Date;
            card.Diagnoses = r.Diagnoses;
            card.Prescription = r.Prescription;
        }

        public static void Fill(IEnumerable<RecordCardView> cards)
        {
            int i = 0;
            foreach (var card in cards) Fill(card, Records[i++ % Records.Length]);
        }

        public static void Fill(IEnumerable<AppointmentCardView> cards, Appointment[] source, string personCaption = "Doctor")
        {
            int i = 0;
            foreach (var card in cards) Fill(card, source[i++ % source.Length], personCaption);
        }
    }
}
