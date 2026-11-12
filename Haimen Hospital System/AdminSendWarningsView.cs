using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AdminSendWarningsView : UserControl
    {
        public AdminSendWarningsView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            btnSendWarning.IconGlyph = Theme.Glyph.Warning;
        }
    }
}
