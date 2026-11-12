using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class PatientRecordView : UserControl
    {
        public PatientRecordView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // Icons (kept out of the designer file on purpose)
            btnAttachFiles.IconGlyph = Theme.Glyph.Add;
            btnSaveRecord.IconGlyph = Theme.Glyph.Check;
            FlowFit.Apply(flowRecords);
            ExampleData.Fill(flowRecords.Controls.OfType<RecordCardView>());
        }
    }
}
