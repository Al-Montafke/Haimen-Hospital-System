using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class AdminRequestInformationUpdateView : UserControl
    {
        public AdminRequestInformationUpdateView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            txtNationalId.IconGlyph = Theme.Glyph.Contact;
            btnSearch.IconGlyph = Theme.Glyph.Search;
            txtRequestSubject.IconGlyph = Theme.Glyph.Edit;
            btnSendRequest.IconGlyph = Theme.Glyph.Mail;
        }
    }
}
