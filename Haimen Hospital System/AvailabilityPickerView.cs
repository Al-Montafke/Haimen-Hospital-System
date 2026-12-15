using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace Haimen_Hospital_System
{
    public partial class AvailabilityPickerView : UserControl
    {
        public AvailabilityPickerView()
        {
            InitializeComponent();
            foreach (var card in DayCards())
                card.Click += (_, _) => DayChosen?.Invoke(card.Date);
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            btnPrevMonth.IconGlyph = "\uE892";
            btnPrevWeek.IconGlyph = "\uE76B";
            btnNextWeek.IconGlyph = "\uE76C";
            btnNextMonth.IconGlyph = "\uE893";
            // The arrows were never wired: the picker always shows the next seven days
            btnPrevMonth.Visible = btnPrevWeek.Visible = btnNextWeek.Visible = btnNextMonth.Visible = false;
            picDoctor.Initials = "DR";
            // Start with the first doctor selected so the card is never empty
            picDoctor.Image = Properties.Resources.Drake_Remoray;
            lbldocname.Text = "Drake Remoray";
            lblprofession.Text = "Surgeon";
        }

        private readonly ToolTip _hoursTip = new();

        public void ShowDoctor(Doctor doctor)
        {
            lbldocname.Text = doctor.Name;
            lblprofession.Text = doctor.Speciality;
            picDoctor.Image = null;
            picDoctor.Initials = Avatar.InitialsOf(doctor.Name);
            lblMonth.Text = DateTime.Today.ToString("MMMM yyyy");

            var cards = DayCards();
            for (int i = 0; i < cards.Length; i++)
            {
                var date = DateTime.Today.AddDays(i);
                cards[i].Date = date;
                var hours = doctor.Schedule.Where(h => h.Day == date.DayOfWeek).ToList();

                cards[i].DayName = date.ToString("ddd dd");
                if (hours.Count == 0)
                {
                    cards[i].TimeStart = "Day off";
                    cards[i].TimeEnd = "";
                }
                else
                {
                    cards[i].TimeStart = hours.Min(h => h.Start).ToString("HH:mm");
                    cards[i].TimeEnd = hours.Max(h => h.End).ToString("HH:mm") + (hours.Count > 1 ? " *" : "");
                }

                // Hovering a day shows the real shifts, so a lunch break isn't hidden behind "09:00 to 17:00"
                _hoursTip.SetToolTip(cards[i], hours.Count == 0 ? "Day off"
                    : $"Works {AppointmentService.HoursOn(doctor, date.DayOfWeek)}" + (hours.Count > 1 ? " (* has a break)" : ""));
            }
        }

        public event Action<DateTime>? DayChosen;

        private DayCardView[] DayCards() =>
            new[] { dayCardView1, dayCardView2, dayCardView3, dayCardView4, dayCardView5, dayCardView6, dayCardView7 };
    }
}
