using HaimenHospital.Core.Models;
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
                Motion.CountUp(lblStatToday, flowAppointments.Controls.OfType<AppointmentCardView>().Count(), 800, 150);
                Motion.CountUp(lblStatOnDuty, flowDoctors.Controls.Count, 800, 220);
                Motion.CountUp(lblStatCheckedIn, 5, 800, 290);
                Motion.CountUp(lblStatWalkIns, 2, 800, 360);
            };
        }

        public ReceptionistHomeView(User user) : this()
        {
            identityBlockHome.ShowUser(user);
        }
    }
}
