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
    public partial class DoctorHomeView : UserControl
    {
        // The designer shows these sample numbers; the User constructor replaces them with real ones
        private int? _todayCount;
        private int _seenCount = 12;
        private int _freeCount = 4;

        public DoctorHomeView()
        {
            InitializeComponent();
            Theme.Apply(this);
            FlowFit.Apply(flowAppointments);
            FlowFit.Apply(flowRecords);
            identityBlockHome.ShowPerson("Dr. Samir Haddad", "HMN-D0317", "1982-0303-2290", "Male", "44", "03 Mar 1982", "samir.haddad@haimen.example", "SH");

            // The first two tiles count the cards in the lists below; the others are the day's tallies.
            Load += (_, _) =>
            {
                Motion.CountUp(lblStatToday, _todayCount ?? flowAppointments.Controls.OfType<AppointmentCardView>().Count(), 800, 150);
                Motion.CountUp(lblStatRecords, flowRecords.Controls.OfType<RecordCardView>().Count(), 800, 220);
                Motion.CountUp(lblStatSeen, _seenCount, 800, 290);
                Motion.CountUp(lblStatFree, _freeCount, 800, 360);
            };
        }

        public DoctorHomeView(User user) : this()
        {
            identityBlockHome.ShowUser(user);
            lblAppointmentsCaption.Text = "Upcoming appointments"; // the list shows every upcoming visit, not only today's
            ShowAppointments(user.UserId);
            ShowRecords(user.UserId);
            CountDay(user.UserId);
        }

        // The tiles: today's visits, different patients seen since Monday, and free half-hour slots left today
        private void CountDay(Guid doctorId)
        {
            var all = new SqlAppointmentRepository().GetForDoctor(doctorId);
            var monday = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));

            _todayCount = all.Count(a => a.Date.Date == DateTime.Today
                                         && a.Status is AppointmentStatus.Booked or AppointmentStatus.Rescheduled);
            _seenCount = all.Where(a => a.Status == AppointmentStatus.Completed && a.Date >= monday)
                            .Select(a => a.PatientId).Distinct().Count();

            var doctor = new SqlDoctorRepository().GetAll().FirstOrDefault(d => d.UserId == doctorId);
            var service = new AppointmentService(new SqlAppointmentRepository());
            _freeCount = doctor is null ? 0 : service.FreeSlots(doctor, DateTime.Today, DateTime.Now).Count;
        }

        private void ShowRecords(Guid doctorId)
        {
            foreach (var sample in flowRecords.Controls.OfType<RecordCardView>().ToList())
            {
                flowRecords.Controls.Remove(sample);
                sample.Dispose();
            }

            var service = new RecordService(new SqlRecordRepository());
            int position = 0;
            foreach (var record in service.ForDoctor(doctorId).Take(5))
            {
                var card = new RecordCardView();
                card.Fill(record, "Patient");
                card.ShowOnly();   // records are opened from Patients, Medical Record
                flowRecords.Controls.Add(card);
                flowRecords.Controls.SetChildIndex(card, position++);
            }
            lblStatRecordsHint.Text = "Latest you wrote (up to 5)";
            noticeLetters.Visible = false;   // the referral-letter notice was sample text; the app has no letters
        }

        private void ShowAppointments(Guid doctorId)
        {
            foreach (var sample in flowAppointments.Controls.OfType<AppointmentCardView>().ToList())
            {
                flowAppointments.Controls.Remove(sample);
                sample.Dispose();
            }

            var service = new AppointmentService(new SqlAppointmentRepository());
            int position = 0;
            foreach (var appointment in service.UpcomingForDoctor(doctorId, DateTime.Today))
            {
                var card = new AppointmentCardView();
                card.Fill(appointment, "Patient");
                card.ShowOnly();
                flowAppointments.Controls.Add(card);
                flowAppointments.Controls.SetChildIndex(card, position++);
            }
        }
    }
}
