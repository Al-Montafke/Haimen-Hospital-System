using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class ReportBugDialog : Form
    {
        public ReportBugDialog()
        {
            InitializeComponent();
            Theme.Apply(this);
            btnSendReport.IconGlyph = Theme.Glyph.Bug;
            Motion.FadeIn(this);
        }
    }
}
