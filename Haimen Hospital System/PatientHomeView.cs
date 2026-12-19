using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;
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
        private int _noticeCount;          // warnings and requests sit above the appointment cards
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
            btnBookAppointment.Click += (_, _) => (FindForm() as Dashboard)?.OpenBook();
            btnViewAllRecords.Click += (_, _) => (FindForm() as Dashboard)?.OpenMyRecords();
            btnRequestUpdate.Visible = false;   // patients can't ask for changes in this version
            ShowNotices(user.UserId);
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
            var upcoming = service.UpcomingForPatient(patientId, DateTime.Today);
            _upcomingCount = upcoming.Count;
            noticeReminder.Visible = upcoming.Count > 0;   // "bring a photo ID to your next visit" needs a next visit
            _daysToNextVisit = upcoming.Count == 0 ? 0 : (upcoming.Min(a => a.Date).Date - DateTime.Today).Days;

            // Upcoming visits first, then the ones finished in the last 30 days (those can be reviewed)
            var completed = service.CompletedForPatient(patientId, DateTime.Now);
            int position = _noticeCount;   // the cards go under the notices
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

        // "Are you sure?", then the appointment number (A1 Figure 11); the helper is shared with the desk
        private void CancelVisit(Appointment appointment)
        {
            if (FindForm() is not Form form || !CancelVisitDialog.TryCancel(form, appointment)) return;

            ShowAppointments(_patientId);
            Motion.CountUp(lblStatUpcoming, _upcomingCount, 600, 0);
        }

        // The admin's warnings (last 30 days) and open information requests, each as a notice above the appointments
        private void ShowNotices(Guid patientId)
        {
            var service = new AdminService(new SqlWarningRepository(), new SqlInfoRequestRepository());
            var messages = new List<string>();
            foreach (var w in service.WarningsFor(patientId).Where(w => w.SentAt >= DateTime.Now.AddDays(-30)))
                messages.Add($"Warning from the hospital ({w.SentAt:dd MMM}): {w.Reason}. {w.Message}");
            foreach (var r in service.OpenRequestsFor(patientId))
                messages.Add($"Information request: {r.Subject}. Due {r.DueDate:dd MMM}.");

            foreach (var text in messages)
            {
                var notice = new NoticeCard
                {
                    IconGlyph = Theme.Glyph.Warning,
                    Message = text,
                    Margin = new Padding(0, 6, 0, 6),
                };
                pnlAppointments.Controls.Add(notice);
                pnlAppointments.Controls.SetChildIndex(notice, _noticeCount++);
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
            catch (SqlException)
            {
                if (FindForm() is Form form) Toast.Show(form, "Can't reach the database. Is LocalDB running?", isError: true);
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
                card.Click += (_, _) => (FindForm() as Dashboard)?.OpenMyRecords(record.RecordId);
                pnlRecords.Controls.Add(card);
            }
        }
    }
}
