using HaimenHospital.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class RecordCardView : UserControl
    {

        private Guid _recId = Guid.NewGuid();
        private string _recDate = "07/12/2026";
        private string _recDiagnoses = "Lung Cancer - stage 4";
        private string _recPrescription = "Advanced Chemical Operations";

        private Guid _docId = Guid.NewGuid();

        public RecordCardView()
        {
            InitializeComponent();
            Theme.Apply(this);
            // A Segoe Fluent folder in the accent colour instead of the heavy black PNG
            btnChooseRecord.Click += (_, e) => OnClick(e);
            picFolderIcon.Image = Theme.GlyphImage("", Theme.Accent);
        }

        [Category("Data")]
        [Description("Assigns record ID to the record")]
        [Browsable(false)]
        //[Editable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public Guid RecordId
        {
            get => _recId;
            set 
            {
                _recId = value;
                lblrecId.Text = value.ToString();
            }
        }

        [Category("Data")]
        [Description("Assigns Id to a doctor")] // Temporary - Doc ID should be assigned somewhere else.
        [Browsable(false)]
        //[Editable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public Guid DoctorId
        {
            get => _docId;
            set
            {
                _docId = value;
                lblDoctorId.Text = value.ToString();
            }
        }

        [Category("Data")]
        [Description("Assigns date to the record")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string RecordDate
        {
            get => _recDate;
            set
            {
                _recDate = value;
                lbldate.Text = value;
            }
        }

        [Category("Data")]
        [Description("Assigns value to the diagnoses property")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Diagnoses
        {
            get => _recDiagnoses;
            set
            {
                _recDiagnoses = value;
                lbldiagnoses.Text = value;
            }
        }

        [Category("Data")]
        [Description("Assigns value to the prescritpion")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string Prescription
        {
            get => _recPrescription;
            set
            {
                _recPrescription = value;
                lblpers.Text = value;
            }
        }

        /// <summary>The card whose record is showing says "Selected", so the user can see which one is open.</summary>
        public void MarkSelected(bool selected)
        {
            btnChooseRecord.Text = selected ? "Selected" : "Select";
            btnChooseRecord.Variant = selected ? ButtonVariant.Primary : ButtonVariant.Soft;
        }

        /// <summary>For lists where there is nothing to open: no button.</summary>
        public void ShowOnly() => btnChooseRecord.Visible = false;

        // A patient's list names the doctor; a doctor's list passes "Patient" to name the patient
        public void Fill(PatientRecord r, string personCaption = "Doctor")
        {
            RecordId = r.RecordId;
            RecordDate = r.Date.ToString("dd MMM yyyy");
            Diagnoses = r.Diagnoses;
            Prescription = r.Prescription;
            DoctorId = r.DoctorId;
            lblDoctorIdCaption.Text = personCaption;   // the name reads better than the id on a card
            lblDoctorId.Text = personCaption == "Doctor" ? r.DoctorName : r.PatientName;
        }
    }
}
