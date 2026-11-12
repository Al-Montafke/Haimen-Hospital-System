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
            ExampleData.Fill(new[] { appointmentCard1, appointmentCard2 }, ExampleData.PatientAppointments);
            ExampleData.Fill(new[] { recordCard1, recordCard2, recordCard3 });

            // The stat tiles count up the first time the page is shown.
            // The first two count the cards in the lists below; the last is days until the next visit.
            Load += (_, _) =>
            {
                Motion.CountUp(lblStatUpcoming, pnlAppointments.Controls.OfType<AppointmentCardView>().Count(), 800, 350);
                Motion.CountUp(lblStatRecords, pnlRecords.Controls.OfType<RecordCardView>().Count(), 800, 400);
                Motion.CountUp(lblStatDays, 3, 800, 450);
            };
        }
    }
}
