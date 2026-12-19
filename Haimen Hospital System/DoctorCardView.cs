using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using HaimenHospital.Core.Models;

namespace Haimen_Hospital_System
{
    
    public partial class DoctorCardView : UserControl
    {
        public Doctor? Doctor {  get; private set; }

        public void Fill(Doctor? doctor)
        {
            Doctor = doctor;
            DoctorName = doctor.Name;
            DoctorProfession = doctor.Speciality;
            DoctorRoom = $"R{doctor.Room}";
            // No doctor in the seed has a photo yet, so show their initials instead of the sample face
            picDoctor.Image = null;
            picDoctor.Initials = Avatar.InitialsOf(doctor.Name);

        }

        /// <summary>The card whose doctor is showing says "Selected", so the user can see which one is chosen.</summary>
        public void MarkSelected(bool selected)
        {
            btnChooseDoctor.Text = selected ? "Selected" : "Select";
            btnChooseDoctor.Variant = selected ? ButtonVariant.Primary : ButtonVariant.Soft;
        }

        /// <summary>For lists where there is nothing to choose: no button and no hand cursor.</summary>
        public void ShowOnly()
        {
            btnChooseDoctor.Visible = false;
            UseNormalCursor(this);
        }

        private static void UseNormalCursor(Control c)
        {
            c.Cursor = Cursors.Default;
            foreach (Control child in c.Controls) UseNormalCursor(child);
        }

        public DoctorCardView()
        {
            InitializeComponent();
            Theme.Apply(this);
            ClickThrough.Apply(this, OnClick);
            // A new card starts with a real photo; the lists assign each doctor's own
            picDoctor.Image = Properties.Resources.Drake_Remoray;
        }

        private string _doctorName = "Drake Remoray";
        private string _doctorProfession = "Surgeon";
        private string _doctorRoom= "R301";

        [Category("Data")]
        [Description("Fills the docotr's name")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string DoctorName
        {
            get => _doctorName;
            set
            {
                _doctorName = value;
                lblDoctorName.Text = value;
            }
        }

        [Category("Data")]
        [Description("Fills the docotr's prfoession")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string DoctorProfession
        {
            get => _doctorProfession;
            set
            {
                _doctorProfession = value;
                lblProfession.Text = value;
            }
        }

        [Category("Data")]
        [Description("Fills the docotr's room")]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]

        public string DoctorRoom
        {
            get => _doctorRoom;
            set
            {
                _doctorRoom = value;
                lblRoom.Text = value;
            }
        }

        [Category("Appearance")]
        [Description("Fills the image of the doctor")]
        [Browsable(true)]
        [Localizable(true)]
        [DefaultValue(null)]
        [DesignerSerializationVisibility (DesignerSerializationVisibility.Visible)]

        public Image? DoctorImage
        {
            get => picDoctor.Image;
            set
            {
                picDoctor.Image = value;
            }
        }


    }
}
