using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class MedicalRecordListView : UserControl
    {
        public MedicalRecordListView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            txtSearch.IconGlyph = Theme.Glyph.Search;
            picDetailDoctor.Initials = "SH";
            FlowFit.Apply(flowRecords);
            ExampleData.Fill(flowRecords.Controls.OfType<RecordCardView>());
        }
    }
}
