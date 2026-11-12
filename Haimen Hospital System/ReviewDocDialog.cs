using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class ReviewDocDialog : Form
    {
        public ReviewDocDialog()
        {
            InitializeComponent();
            Theme.Apply(this);
            boxdocimg.Initials = "DR";
            Motion.FadeIn(this);
        }
    }
}
