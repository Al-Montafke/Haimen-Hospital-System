using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HaimenHospital.Core.Models;

namespace Haimen_Hospital_System
{
    public partial class AppointmentCardView : UserControl
    {

        public Appointment? Appointment { get; private set; }
        public event EventHandler? CancelClicked;
        public event EventHandler? RescheduleClicked;
        public event EventHandler? ReviewClicked;
        public event EventHandler? CompleteClicked;
        private readonly ModernButton btnComplete;
        public AppointmentCardView()
        {
            InitializeComponent();
            Theme.Apply(this);
            btncncl.Click += (_, e) => CancelClicked?.Invoke(this, e);
            btnresched.Click += (_, e) => RescheduleClicked?.Invoke(this, e);
            btnrviw.Click += (_, e) => ReviewClicked?.Invoke(this, e);

            // The desk's button is made here, a copy of Review's look, so the designer file stays as it is
            btnComplete = new ModernButton
            {
                Text = "Complete",
                Font = btnrviw.Font,
                Size = btnrviw.Size,
                Location = btnresched.Location,
                Variant = ButtonVariant.Primary,
                Visible = false,
            };
            btnrviw.Parent!.Controls.Add(btnComplete);
            btnComplete.Click += (_, e) => CompleteClicked?.Invoke(this, e);
        }

        // The card's labels keep the designer's names, so these properties are the readable way to fill them.
        // (lbldate holds the person's name and lbldocname holds the date, a quirk of the original layout.)

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("The appointment number, e.g. APT-1042")]
        public string AppointmentNo { get => lblappno.Text; set => lblappno.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Who the appointment is with")]
        public string PersonName { get => lbldate.Text; set => lbldate.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("The caption above the name (Doctor or Patient)")]
        public string PersonCaption { get => lblDocCaption.Text; set => lblDocCaption.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Date and time of the visit")]
        public string VisitDate { get => lbldocname.Text; set => lbldocname.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("When the appointment was booked")]
        public string BookedAt { get => lblbookat.Text; set => lblbookat.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Booked, Confirmed, ...")]
        public string Status { get => lblstatus.Text; set => lblstatus.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Why the visit is happening")]
        public string Reason { get => lblrsn.Text; set => lblrsn.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Day number on the date badge")]
        public string BadgeDay { get => lblBadgeDay.Text; set => lblBadgeDay.Text = value; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Month on the date badge")]
        public string BadgeMonth { get => lblBadgeMonth.Text; set => lblBadgeMonth.Text = value; }
        public void Fill(Appointment a, string personCaption = "Doctor")
        {
            Appointment = a;
            AppointmentNo = a.Number;   // the same property the cancel dialog checks
            PersonCaption = personCaption;
            PersonName = personCaption == "Doctor" ? a.DoctorName : a.PatientName;
            VisitDate = a.Date.ToString("dd MMM yyyy, HH:mm");
            BookedAt = a.BookedAt.ToString("dd MMM yyyy");
            Status = a.Status.ToString();
            Reason = a.Reason;
            BadgeDay = a.Date.ToString("dd");
            BadgeMonth = a.Date.ToString("MMM").ToUpper();

            // Only the actions that make sense for this status: change an upcoming visit, review a finished one
            bool upcoming = a.Status is AppointmentStatus.Booked or AppointmentStatus.Rescheduled;
            btnresched.Visible = upcoming;
            btncncl.Visible = upcoming;
            btnrviw.Visible = a.Status == AppointmentStatus.Completed;
            if (!upcoming) btnrviw.Left = btnresched.Left;   // alone on the card, so it takes the first place
        }

        // The doctor's card: only the patient or the desk can cancel or move a visit
        public void ShowOnly() => btnresched.Visible = btncncl.Visible = btnrviw.Visible = btnComplete.Visible = false;

        // The front desk's card: no patient actions, only Complete once the visit has started
        public void ShowDeskActions(DateTime now)
        {
            btnresched.Visible = btncncl.Visible = btnrviw.Visible = false;
            btnComplete.Visible = Appointment != null
                && Appointment.Status is (AppointmentStatus.Booked or AppointmentStatus.Rescheduled)
                && Appointment.Date <= now;
        }
    }
}

