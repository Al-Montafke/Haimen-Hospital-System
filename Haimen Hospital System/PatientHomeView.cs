using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class PatientHomeView : UserControl
    {
        private int _upcomingCount = 2;   // the sample value the designer shows
        private int _daysToNextVisit = 3; // the sample value the designer shows; the real one is set from the appointments
        private Guid _patientId;
        // The empty constructor is for the designer to not break, when the designer loads, a _user.UserId can't pass.
        public PatientHomeView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Icons and avatar initials (kept out of the designer file on purpose)
            btnRequestUpdate.IconGlyph = Theme.Glyph.Edit;
            btnBookAppointment.IconGlyph = Theme.Glyph.Add;
            picuimg.Initials = Avatar.InitialsOf(lblname.Text);

            // Cards stretch to the width of their list
            FlowFit.Apply(pnlAppointments);
            FlowFit.Apply(pnlRecords);

            // The stat tiles count up the first time the page is shown.
            // The first two count the cards in the lists below; the last is days until the next visit.
            Load += (_, _) =>
            {
                Motion.CountUp(lblStatUpcoming, _upcomingCount, 800, 350);
                Motion.CountUp(lblStatRecords, pnlRecords.Controls.OfType<RecordCardView>().Count(), 800, 400);
                Motion.CountUp(lblStatDays, _daysToNextVisit, 800, 450);
            };
        }
        public PatientHomeView(User user) : this()
        {
            ShowProfile(user);
            _patientId = user.UserId;
            ShowAppointments(user.UserId);
            ShowRecords(user.UserId);
        }

        // The profile card and "User information" show the signed-in patient instead of the sample person
        private void ShowProfile(User user)
        {
            lblProfileName.Text = user.Name;
            picuimg.Initials = Avatar.InitialsOf(user.Name);
            lbluid.Text = IdentityBlockView.CodeOf(user.UserId);
            lblnid.Text = user.NationalId;
            lblname.Text = user.Name;
            lblgndr.Text = IdentityBlockView.OrNotStated(user.Gender);
            lblage.Text = user.Age.ToString();
            lblbday.Text = user.Birthday.ToString("dd MMM yyyy");
            lblmail.Text = user.Email;
            lblethn.Text = IdentityBlockView.OrNotStated(user.Ethnicity);
        }

        private void ShowAppointments(Guid patientId)
        {
            foreach (var sample in pnlAppointments.Controls.OfType<AppointmentCardView>().ToList())
            {
                pnlAppointments.Controls.Remove(sample);
                sample.Dispose();
            }

            var service = new AppointmentService(new SqlAppointmentRepository());
            var upcoming = service.UpcomingForPatient(patientId);
            _upcomingCount = upcoming.Count;
            _daysToNextVisit = upcoming.Count == 0 ? 0 : (upcoming.Min(a => a.Date).Date - DateTime.Today).Days;

            // Upcoming visits first, then the ones finished in the last 30 days (those can be reviewed)
            var completed = service.CompletedForPatient(patientId, DateTime.Now);
            int position = 0;
            foreach (var appointment in upcoming.Concat(completed))
            {
                var card = new AppointmentCardView();
                card.Fill(appointment, "Doctor");
                card.CancelClicked += (_, _) => CancelVisit(card.Appointment!);
                card.RescheduleClicked += (_, _) => (FindForm() as Dashboard)?.OpenReschedule(card.Appointment!);
                card.ReviewClicked += (_, _) => ReviewDoctor(card.Appointment!);
                pnlAppointments.Controls.Add(card);
                pnlAppointments.Controls.SetChildIndex(card, position++);
            }
        }

        private void CancelVisit(Appointment appointment)
        {
            var answer = MessageBox.Show($"Cancel your visit with {appointment.DoctorName} on {appointment.Date:dd MMM, HH:mm}?",
                "Cancel appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            try
            {
                new AppointmentService(new SqlAppointmentRepository()).Cancel(appointment);
                ShowAppointments(_patientId);
                Motion.CountUp(lblStatUpcoming, _upcomingCount, 600, 0);
                if (FindForm() is Form form) Toast.Show(form, "Appointment cancelled");
            }
            catch (InvalidOperationException ex)
            {
                if (FindForm() is Form form) Toast.Show(form, ex.Message, isError: true);
            }
        }

        private void ReviewDoctor(Appointment visit)
        {
            using var dialog = new ReviewDocDialog(visit.DoctorName);
            if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

            try
            {
                new ReviewService(new SqlReviewRepository(), new SqlAppointmentRepository())
                    .Submit(_patientId, visit.DoctorId, dialog.Stars, dialog.Description);
                if (FindForm() is Form form) Toast.Show(form, $"Thank you. Your review of {visit.DoctorName} is saved");
            }
            catch (InvalidOperationException ex)
            {
                if (FindForm() is Form form) Toast.Show(form, ex.Message, isError: true);
            }
        }

        private void ShowRecords(Guid patientId)
        {
            foreach (var sample in pnlRecords.Controls.OfType<RecordCardView>().ToList())
            {
                pnlRecords.Controls.Remove(sample);
                sample.Dispose();
            }
            foreach (var record in new RecordService(new SqlRecordRepository()).ForPatient(patientId).Take(3))   // Home shows the latest three
            {
                var card = new RecordCardView();
                card.Fill(record);
                pnlRecords.Controls.Add(card);
            }
        }
    }
}
