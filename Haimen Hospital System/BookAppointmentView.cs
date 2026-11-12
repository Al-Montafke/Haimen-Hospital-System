using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class BookAppointmentView : UserControl
    {
        public BookAppointmentView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons and motion (kept out of the designer file on purpose)
            txtSearch.IconGlyph = Theme.Glyph.Search;
            btnBookConfirm.IconGlyph = Theme.Glyph.Check;
            FlowFit.Apply(flowDoctors);
        }
    }
}
