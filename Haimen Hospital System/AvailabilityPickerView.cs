using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AvailabilityPickerView : UserControl
    {
        public AvailabilityPickerView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            btnPrevMonth.IconGlyph = "\uE892";
            btnPrevWeek.IconGlyph = "\uE76B";
            btnNextWeek.IconGlyph = "\uE76C";
            btnNextMonth.IconGlyph = "\uE893";
            picDoctor.Initials = "DR";
            // Start with the first doctor selected so the card is never empty
            picDoctor.Image = Properties.Resources.Drake_Remoray;
            lbldocname.Text = "Drake Remoray";
            lblprofession.Text = "Surgeon";
        }
    }
}
