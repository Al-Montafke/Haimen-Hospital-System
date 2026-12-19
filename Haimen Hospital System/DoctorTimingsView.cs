using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace Haimen_Hospital_System
{
    public partial class DoctorTimingsView : UserControl
    {
        private readonly Label lblDetails = new() { AutoSize = true, Margin = new Padding(0, 0, 0, 10) };
        private readonly List<Doctor> _doctors;
        private ListView? _week;
        private Doctor? _shown;

        public DoctorTimingsView()
        {
            InitializeComponent();
            AddDetailsRow();
            Theme.Apply(this);
            lblDetails.Font = Theme.Body;
            lblDetails.ForeColor = Theme.TextMuted;
            // The day cards don't need the designer's 340, and the list below needs room for all seven days
            tblTimetableCol.RowStyles[0].Height = LogicalToDeviceUnits(300);
            // Icons (kept out of the designer file on purpose)
            txtSearch.IconGlyph = Theme.Glyph.Search;
            txtSearch.PlaceholderText = "Doctor name";
            FlowFit.Apply(flowDoctors);
            lblWeekCaption.Text = "The next 7 days";
            AutoScrollMinSize = new Size(0, 800);   // a small window scrolls instead of squashing the list

            // The drop-down sorts; its items are in the same order as the DoctorOrder enum.
            // No "Rating": reviews are not shown to patients
            lblFilterBy.Text = "Sort by";
            cmbFilter.Items.Clear();
            cmbFilter.Items.AddRange(new object[] { "Name", "Speciality", "Experience", "Working today" });
            cmbFilter.SelectedIndex = 0;

            _doctors = new SqlDoctorRepository().GetAll();
            txtSearch.TextChanged += (_, _) => ShowDoctors();
            cmbFilter.SelectedIndexChanged += (_, _) => ShowDoctors();
            availabilityPicker.DayChosen += HighlightDay;

            ShowDoctors();
            var first = flowDoctors.Controls.OfType<DoctorCardView>().FirstOrDefault();
            if (first?.Doctor != null) SelectDoctor(first.Doctor);
        }

        // A line for the chosen doctor's details, between the caption and the list
        private void AddDetailsRow()
        {
            tblWeek.RowCount = 3;
            tblWeek.RowStyles.Insert(1, new RowStyle(SizeType.AutoSize));
            tblWeek.SetRow(hostWeek, 2);
            tblWeek.Controls.Add(lblDetails, 0, 1);
        }

        private void ShowDoctors()
        {
            // Clears the designer's sample cards the first time, and the old results after that
            foreach (var old in flowDoctors.Controls.Cast<Control>().ToList())
            {
                flowDoctors.Controls.Remove(old);
                old.Dispose();
            }

            var found = AppointmentService.SearchDoctors(
                _doctors, txtSearch.Text, (DoctorOrder)cmbFilter.SelectedIndex, DateTime.Today.DayOfWeek);

            foreach (var doctor in found)
            {
                var card = new DoctorCardView();
                card.Fill(doctor);
                card.Click += (_, _) => SelectDoctor(card.Doctor!);   // the Select button, or anywhere on the card
                flowDoctors.Controls.Add(card);
            }

            if (found.Count == 0)
                flowDoctors.Controls.Add(new Label { Text = "No doctor has that name", AutoSize = true, Font = Theme.Body });
            MarkSelectedCard();
        }

        private void MarkSelectedCard()
        {
            foreach (var card in flowDoctors.Controls.OfType<DoctorCardView>())
                card.MarkSelected(card.Doctor?.UserId == _shown?.UserId);
        }

        private void SelectDoctor(Doctor doctor)
        {
            if (_shown?.UserId == doctor.UserId) return;   // already showing
            _shown = doctor;
            MarkSelectedCard();
            availabilityPicker.ShowDoctor(doctor);
            lblDetails.Text = $"{doctor.Name}, {doctor.Speciality}. {doctor.ExperienceYears} years' experience, room R{doctor.Room}.\n"
                + $"Works: {AppointmentService.WeeklyHours(doctor)}";

            var list = NewWeekList();
            var service = new AppointmentService(new SqlAppointmentRepository());
            foreach (var row in service.WeekFor(doctor, DateTime.Now))
            {
                bool working = row.Hours.Length > 0;
                list.Items.Add(new ListViewItem(new[]
                {
                    row.Date.ToString("ddd dd MMM"),
                    working ? row.Hours : "Day off",
                    working ? row.Booked.ToString() : "",
                    working ? row.Free.ToString() : "",
                }));
            }

            _week = list;
            Motion.SlideIn(hostWeek, list);   // replaces the old list, and the designer's sample one the first time
        }

        private static ListView NewWeekList()
        {
            var list = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                Font = Theme.Body,
            };
            list.Columns.Add("Day", 150);
            list.Columns.Add("Hours", 230);
            list.Columns.Add("Booked", 90);
            list.Columns.Add("Free slots", 100);
            Theme.Apply(list);
            return list;
        }

        // Clicking a day card picks the same day in the list
        private void HighlightDay(DateTime date)
        {
            int row = (date.Date - DateTime.Today).Days;
            if (_week is null || row < 0 || row >= _week.Items.Count) return;

            _week.Focus();
            _week.Items[row].Selected = true;
            _week.EnsureVisible(row);
        }
    }
}
