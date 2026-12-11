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
        public DoctorHomeView()
        {
            InitializeComponent();
            Theme.Apply(this);
            FlowFit.Apply(flowAppointments);
            FlowFit.Apply(flowRecords);
            identityBlockHome.ShowPerson("Dr. Samir Haddad", "HMN-D0317", "1982-0303-2290", "Male", "44", "03 Mar 1982", "samir.haddad@haimen.example", "SH");
            ExampleData.Fill(flowAppointments.Controls.OfType<AppointmentCardView>(), ExampleData.DoctorAppointments, "Patient");
            ExampleData.Fill(flowRecords.Controls.OfType<RecordCardView>());

            // The first two tiles count the cards in the lists below; the others are the day's tallies.
            Load += (_, _) =>
            {
                Motion.CountUp(lblStatToday, flowAppointments.Controls.OfType<AppointmentCardView>().Count(), 800, 150);
                Motion.CountUp(lblStatRecords, flowRecords.Controls.OfType<RecordCardView>().Count(), 800, 220);
                Motion.CountUp(lblStatSeen, 12, 800, 290);
                Motion.CountUp(lblStatFree, 4, 800, 360);
            };
        }

        public DoctorHomeView(Guid doctorId) : this()
        {
            ShowAppointments(doctorId);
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
            foreach (var appointment in service.UpcomingForDoctor(doctorId))
            {
                var card = new AppointmentCardView();
                card.Fill(appointment, "Patient");
                flowAppointments.Controls.Add(card);
                flowAppointments.Controls.SetChildIndex(card, position++);
            }
        }
    }
}
