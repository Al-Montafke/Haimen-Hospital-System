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
    public partial class ReceptionistHomeView : UserControl
    {
        private int _todayCount = 2, _bookedAtDesk = 5, _freeToday = 2;
        public ReceptionistHomeView()
        {
            InitializeComponent();
            Theme.Apply(this);
            FlowFit.Apply(flowAppointments);
            FlowFit.Apply(flowDoctors);
            identityBlockHome.ShowPerson("Marta Kowalski", "HMN-R0452", "1990-0127-6628", "Female", "36", "27 Jan 1990", "marta.kowalski@haimen.example", "MK");
            ExampleData.Fill(flowAppointments.Controls.OfType<AppointmentCardView>(), ExampleData.FrontDeskAppointments);

            // The first two tiles count the cards in the lists below; the others are the day's tallies.
            Load += (_, _) =>
            {
                Motion.CountUp(lblStatToday, _todayCount, 800, 150);
                Motion.CountUp(lblStatOnDuty, flowDoctors.Controls.OfType<DoctorCardView>().Count(), 800, 220);
                Motion.CountUp(lblStatCheckedIn, _bookedAtDesk, 800, 290);
                Motion.CountUp(lblStatWalkIns, _freeToday, 800, 360);
            };
        }

        public ReceptionistHomeView(User user) : this()
        {
            identityBlockHome.ShowUser(user);
            lblAppointmentsCaption.Text = "Upcoming appointments";
            lblStatCheckedInCaption.Text = "BOOKED AT THE DESK";
            lblStatCheckedInHint.Text = "Upcoming visits";
            lblStatWalkInsCaption.Text = "FREE SLOTS TODAY";
            lblStatWalkInsHint.Text = "Across doctors on duty";
            ShowAppointments();
            ShowDoctorsOnDuty();
        }

        private void ShowAppointments()
        {
            foreach (var sample in flowAppointments.Controls.OfType<AppointmentCardView>().ToList())
            {
                flowAppointments.Controls.Remove(sample);
                sample.Dispose();
            }

            var upcoming = new AppointmentService(new SqlAppointmentRepository()).UpcomingFrom(DateTime.Now);
            _todayCount = upcoming.Count(a => a.Date.Date == DateTime.Today);
            _bookedAtDesk = upcoming.Count(a => a.BookedByReceptionistId != null);

            foreach (var appointment in upcoming)
            {
                var card = new AppointmentCardView();
                card.Fill(appointment, "Patient");
                flowAppointments.Controls.Add(card);
            }
        }

        private void ShowDoctorsOnDuty()
        {
            foreach (var sample in flowDoctors.Controls.OfType<DoctorCardView>().ToList())
            {
                flowDoctors.Controls.Remove(sample);
                sample.Dispose();
            }

            var service = new AppointmentService(new SqlAppointmentRepository());
            _freeToday = 0;
            foreach (var doctor in new SqlDoctorRepository().GetAll())
            {
                if (!doctor.Schedule.Any(h => h.Day == DateTime.Today.DayOfWeek))
                    continue;

                var card = new DoctorCardView();
                card.Fill(doctor);
                flowDoctors.Controls.Add(card);
                _freeToday += service.FreeSlots(doctor, DateTime.Today, DateTime.Now).Count;
            }

            if (!flowDoctors.Controls.OfType<DoctorCardView>().Any())
                flowDoctors.Controls.Add(new Label
                {
                    Text = "No doctors are working today",
                    AutoSize = true,
                    Font = lblHomeSub.Font,
                    ForeColor = lblHomeSub.ForeColor,
                    Margin = new Padding(4, 8, 4, 4),
                });
        }
    }
}
