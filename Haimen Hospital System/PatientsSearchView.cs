using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class PatientsSearchView : UserControl
    {
        public PatientsSearchView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            textNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            btnViewRecord.IconGlyph = Theme.Glyph.Document;
        }
    }
}
