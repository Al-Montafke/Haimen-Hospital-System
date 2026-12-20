using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;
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
        private readonly Guid? _receptionistId;
        private Doctor? _selectedDoctor;
        private readonly Appointment? _moving;
        private List<Doctor> _doctors = new();

        private readonly RoundedInput txtPatientId = new()
        {
            Dock = DockStyle.Fill,
            Height = 44,
            Margin = new Padding(0, 0, 0, 12),
            PlaceholderText = "Patient's national ID, e.g. 2001-0130-0005",
        };

        public BookAppointmentView()
        {
            InitializeComponent();
            AddTimeRow();
            Theme.Apply(this);

            // Inline validation: rules are registered once, the action button runs them (front-end only)
            errorProvider.Icon = Theme.ErrorIcon();
            _validator = new FormValidator(errorProvider)
                .Require(txtReason, "Tell us the reason for the visit");
            btnBookConfirm.Click += (_, _) => BookSelected();
            btnBookCancel.Click += (_, _) => (FindForm() as Dashboard)?.GoHome();
            // Icons and motion (kept out of the designer file on purpose)
            txtSearch.IconGlyph = Theme.Glyph.Search;
            txtReason.MaxLength = 500;   // the Reason column's size
            btnBookConfirm.IconGlyph = Theme.Glyph.Check;
            FlowFit.Apply(flowDoctors);
        }
        
        public BookAppointmentView(Guid userId) : this()
        {
            _patientId = userId;
            availabilityPicker.DayChosen += ShowFreeTimes;
            cmbTime.FormattingEnabled = true;
            cmbTime.FormatString = "ddd dd MMM, HH:mm";
            cmbTime.SelectedIndexChanged += (_, _) => ShowSummary();
            txtSearch.PlaceholderText = "Doctor name"; // the designer's sample name is only for the design view

            // Search and sort work like Doctor timings; the items follow the DoctorOrder enum
            lblFilterBy.Text = "Sort by";
            cmbFilter.Items.Clear();
            cmbFilter.Items.AddRange(new object[] { "Name", "Speciality", "Experience", "Working today" });
            cmbFilter.SelectedIndex = 0;
            _doctors = new SqlDoctorRepository().GetAll();
            ShowDoctors();
            txtSearch.TextChanged += (_, _) => ShowDoctors();
            cmbFilter.SelectedIndexChanged += (_, _) => ShowDoctors();
        }

        public BookAppointmentView(Guid userId, Appointment moving) : this(userId)
        {
            _moving = moving;
            var card = flowDoctors.Controls.OfType<DoctorCardView>().FirstOrDefault(c => c.Doctor?.UserId == moving.DoctorId);
            if (card?.Doctor != null) SelectDoctor(card.Doctor);
            flowDoctors.Enabled = txtSearch.Enabled = cmbFilter.Enabled = false;   // a moved visit keeps its doctor
            lblPageTitle.Text = "Reschedule an appointment";
            lblPageSub.Text = $"Choose a new day and time for the visit on {moving.Date:ddd dd MMM, HH:mm}. The doctor and reason stay the same.";
            txtReason.Text = moving.Reason;
            txtReason.ReadOnly = true;
            btnBookConfirm.Text = "Move visit";
        }

        public BookAppointmentView(User receptionist) : this(Guid.Empty)
        {
            _receptionistId = receptionist.UserId;
            AddPatientRow();
            _validator.NationalId(txtPatientId);
            btnBookConfirm.Text = "Book for patient";
            lblPageTitle.Text = "Book for a patient";
            lblPageSub.Text = "Enter the patient's national ID, pick a doctor and a free time, and note the reason.";
        }

        private void AddPatientRow()
        {
            var lblPatient = new Label
            {
                Text = "Patient",
                AutoSize = true,
                Font = lblReasonCaption.Font,
                ForeColor = lblReasonCaption.ForeColor,
                Margin = lblReasonCaption.Margin,
            };
            txtPatientId.Font = txtSearch.Font;
            txtPatientId.IconGlyph = Theme.Glyph.Contact;

            tblReason.SuspendLayout();
            foreach (Control c in tblReason.Controls)
                tblReason.SetRow(c, tblReason.GetRow(c) + 2);

            tblReason.RowCount += 2;
            tblReason.RowStyles.Insert(0, new RowStyle(SizeType.AutoSize));
            tblReason.RowStyles.Insert(0, new RowStyle(SizeType.AutoSize));
            tblReason.Controls.Add(lblPatient, 0, 0);
            tblReason.Controls.Add(txtPatientId, 0, 1);
            tblReason.ResumeLayout();
        }


        private void ShowDoctors()
        {
            // Clears the designer's sample cards the first time, and the old results after that
            foreach (var old in flowDoctors.Controls.OfType<Control>().Where(c => c is DoctorCardView or Label).ToList())
            {
                flowDoctors.Controls.Remove(old);
                old.Dispose();
            }

            var found = AppointmentService.SearchDoctors(
                _doctors, txtSearch.Text, (DoctorOrder)Math.Max(0, cmbFilter.SelectedIndex), DateTime.Today.DayOfWeek);
            foreach (var doctor in found)
            {
                var card = new DoctorCardView();
                card.Fill(doctor);
                card.Click += (_, _) => SelectDoctor(card.Doctor!);
                flowDoctors.Controls.Add(card);
            }
            if (found.Count == 0)
                flowDoctors.Controls.Add(new Label { Text = "No doctor has that name", AutoSize = true, Font = Theme.Body });

            // The first doctor is chosen on opening; a search keeps the one already chosen
            if (_selectedDoctor is null && found.Count > 0) SelectDoctor(found[0]);
            MarkSelectedCard();
        }

        private void MarkSelectedCard()
        {
            foreach (var card in flowDoctors.Controls.OfType<DoctorCardView>())
                card.MarkSelected(card.Doctor?.UserId == _selectedDoctor?.UserId);
        }

        private void SelectDoctor(Doctor doctor)
        {
            if (_selectedDoctor?.UserId == doctor.UserId) return;   // already chosen: keep the day and time picked
            _selectedDoctor = doctor;
            MarkSelectedCard();
            availabilityPicker.ShowDoctor(doctor);
            cmbTime.Items.Clear();
            ShowSummary();
        }

        // The Summary card repeats what is chosen so far: the doctor, then the day and time once one is picked
        private void ShowSummary()
        {
            if (_selectedDoctor is null) return;
            lblSummaryDoctor.Text = $"{_selectedDoctor.Name}, {_selectedDoctor.Speciality}";
            lblSummaryRoom.Text = $"R{_selectedDoctor.Room}";
            lblSummaryWhere.Text = $"Level {_selectedDoctor.Room / 100}"; // rooms are numbered by floor: R204 is on level 2

            if (cmbTime.SelectedItem is DateTime slot)
            {
                lblSummaryDate.Text = slot.ToString("ddd dd MMM yyyy");
                lblSummaryTime.Text = $"{slot:HH:mm} - {slot.AddMinutes(30):HH:mm}";
            }
            else
            {
                lblSummaryDate.Text = "Choose a day";
                lblSummaryTime.Text = "-";
            }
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

        private void BookSelected()
        {
            if (!_validator.Validate()) return;
            if (_selectedDoctor is null || cmbTime.SelectedItem is not DateTime slot)
            {
                ShowError("Choose a doctor, a day and a time first");
                return;
            }

            try
            {
                var patientId = _patientId;
                var bookedFor = "";
                if (_receptionistId != null)
                {
                    var patient = new SqlUserRepository().GetByNationalId(txtPatientId.Text.Trim());
                    if (patient is not Patient)
                    {
                        ShowError("No patient has that national ID");
                        return;
                    }
                    patientId = patient.UserId;
                    bookedFor = patient.Name + " ";
                }
                var service = new AppointmentService(new SqlAppointmentRepository());
                if (_moving is null)
                {
                    service.Book(patientId, _selectedDoctor, slot, txtReason.Text, DateTime.Now, _receptionistId);
                    (FindForm() as Dashboard)?.SetStatus($"Booked {bookedFor}with {_selectedDoctor.Name} on {slot:ddd dd MMM, HH:mm}");
                    txtReason.Clear();
                    txtPatientId.Text = "";
                }
                else
                {
                    // A1 Figure 11: "Confirm new date?" before anything changes
                    var answer = MessageBox.Show($"Move the visit with {_selectedDoctor.Name} from {_moving.Date:ddd dd MMM, HH:mm} to {slot:ddd dd MMM, HH:mm}?",
                        "Confirm new date", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (answer != DialogResult.Yes) return;

                    service.Reschedule(_moving, _selectedDoctor, slot, DateTime.Now);
                    (FindForm() as Dashboard)?.SetStatus($"Moved to {slot:ddd dd MMM, HH:mm}");
                    btnBookConfirm.Enabled = false;   // one move each time: a second press would move it again
                    return;                           // keeps the new day and time on screen
                }
                ShowFreeTimes(slot); // to reload the list
            }

            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (SqlException) { ShowError("Can't reach the database. is LocalDB running?"); }
        }

        private void ShowError(string message)
        {
            if (FindForm() is Form form) Toast.Show(form, message, isError: true);
        }
    }
}
