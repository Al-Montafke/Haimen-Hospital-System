using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class RescheduleDialog : Form
    {
        public RescheduleDialog()
        {
            InitializeComponent();
            Theme.Apply(this);
            btnRescheduleConfirm.IconGlyph = Theme.Glyph.Calendar;
            Motion.FadeIn(this);
        }
    }
}
