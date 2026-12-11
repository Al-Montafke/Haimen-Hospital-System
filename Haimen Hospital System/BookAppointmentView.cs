using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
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

        private readonly ComboBox cmbTime = new()
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 12),
        };
        private readonly Guid _patientId;

        private Doctor? _selectedDoctor;

        public BookAppointmentView()
        {
            InitializeComponent();
            AddTimeRow();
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
            availabilityPicker.DayChosen += ShowFreeTimes;
            cmbTime.FormattingEnabled = true;
            cmbTime.FormatString = "ddd dd MMM, HH:mm";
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
            cmbTime.Items.Clear();
        }

        private void AddTimeRow()
        {
            var lblTime = new Label
            {
                Text = "Time",
                AutoSize = true,
                Font = lblReasonCaption.Font,
                ForeColor = lblReasonCaption.ForeColor,
                Margin = lblReasonCaption.Margin,
            };
            cmbTime.Font = cmbFilter.Font;
            cmbTime.FlatStyle = cmbFilter.FlatStyle;

            tblReason.SuspendLayout();
            tblReason.RowCount = 4;
            tblReason.RowStyles.Insert(0, new RowStyle(SizeType.AutoSize));
            tblReason.RowStyles.Insert(0, new RowStyle(SizeType.AutoSize));
            tblReason.SetRow(lblReasonCaption, 2);
            tblReason.SetRow(hostReason, 3);
            tblReason.Controls.Add(lblTime, 0, 0);
            tblReason.Controls.Add(cmbTime, 0, 1);
            tblReason.ResumeLayout();
        }

        private void ShowFreeTimes(DateTime date)
        {
            cmbTime.Items.Clear();
            if (_selectedDoctor is null) return;

            var service = new AppointmentService(new SqlAppointmentRepository());
            foreach (var slot in service.FreeSlots(_selectedDoctor, date, DateTime.Now))
                cmbTime.Items.Add(slot);

            if (cmbTime.Items.Count > 0) cmbTime.SelectedIndex = 0;
            else (FindForm() as Dashboard)?.SetStatus($"No free times on {date:ddd dd MMM}");
        }
    }
}
