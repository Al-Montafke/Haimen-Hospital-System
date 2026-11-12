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
    }
}
