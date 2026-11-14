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
        private readonly FormValidator _validator;

        public PatientRecordView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Require(txtEditDiagnoses, "Enter the diagnoses");
            btnSaveRecord.Click += (_, _) =>
            {
                if (_validator.Validate()) (FindForm() as Dashboard)?.SetStatus("Record ready to save");
            };
            // Icons (kept out of the designer file on purpose)
            btnAttachFiles.IconGlyph = Theme.Glyph.Add;
            btnSaveRecord.IconGlyph = Theme.Glyph.Check;
            FlowFit.Apply(flowRecords);
            ExampleData.Fill(flowRecords.Controls.OfType<RecordCardView>());
        }
    }
}
