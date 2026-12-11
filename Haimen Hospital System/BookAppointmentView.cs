using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Haimen_Hospital_System
{
    public partial class BookAppointmentView : UserControl
    {
        private readonly FormValidator _validator;
        private readonly Guid _patientId;

        private Doctor? _selectedDoctor;

        public BookAppointmentView()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Require(txtReason, "Tell us the reason for the visit");
            btnBookConfirm.Click += (_, _) =>
            {
                if (_validator.Validate()) (FindForm() as Dashboard)?.SetStatus("Appointment ready to book");
            };
            // Icons and motion (kept out of the designer file on purpose)
            txtSearch.IconGlyph = Theme.Glyph.Search;
            btnBookConfirm.IconGlyph = Theme.Glyph.Check;
            FlowFit.Apply(flowDoctors);
        }
        
        public BookAppointmentView(Guid userId) : this()
        {
            _patientId = userId;
            ShowDoctors();
        }

        private void ShowDoctors()
        {
            foreach (var sample in flowDoctors.Controls.OfType<DoctorCardView>().ToList())
            {
                flowDoctors.Controls.Remove(sample);
                sample.Dispose();
            }

            foreach (var doctor in new SqlDoctorRepository().GetAll())
            {
                var card = new DoctorCardView();
                card.Fill(doctor);
                card.Click += (_, _) => SelectDoctor(card.Doctor!);
                flowDoctors.Controls.Add(card);
            }

            var first = flowDoctors.Controls.OfType<DoctorCardView>().FirstOrDefault();
            if (first?.Doctor != null) SelectDoctor(first.Doctor);
        }
        private void SelectDoctor(Doctor doctor)
        {
            _selectedDoctor = doctor;
            availabilityPicker.ShowDoctor(doctor);
        }

    }
}
