using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;

namespace Haimen_Hospital_System
{
    // The second half of cancelling (A1 design, Figure 11): type the appointment number on the card
    public class CancelVisitDialog : Form
    {
        private readonly RoundedInput txtNumber = new()
        {
            Location = new Point(24, 80),
            Size = new Size(372, 48),
            PlaceholderText = "APT-....",
        };
        private readonly FormValidator _validator;

        private CancelVisitDialog(Appointment appointment)
        {
            Text = "Cancel appointment";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(420, 204);
            BackColor = Theme.Background;

            var lblAsk = new Label
            {
                Text = $"To cancel the visit with {appointment.DoctorName} on {appointment.Date:dd MMM, HH:mm}, type its appointment number.",
                Location = new Point(24, 20),
                Size = new Size(372, 48),
                Font = Theme.Body,
                ForeColor = Theme.Text,
            };
            var btnBack = new ModernButton
            {
                Text = "Back",
                Variant = ButtonVariant.Ghost,
                Location = new Point(128, 144),
                DialogResult = DialogResult.Cancel,
            };
            var btnConfirm = new ModernButton
            {
                Text = "Cancel visit",
                Variant = ButtonVariant.Danger,
                Location = new Point(264, 144),
                Width = 132,
            };
            Controls.AddRange(new Control[] { lblAsk, txtNumber, btnBack, btnConfirm });
            AcceptButton = btnConfirm;
            CancelButton = btnBack;

            var errorProvider = new ErrorProvider { ContainerControl = this, Icon = Theme.ErrorIcon() };
            _validator = new FormValidator(errorProvider)
                .Custom(txtNumber, () => appointment.NumberMatches(txtNumber.Text), "That number doesn't match the card");

            // A wrong number keeps the dialog open, so it asks again until it is right
            btnConfirm.Click += (_, _) =>
            {
                if (_validator.Validate()) DialogResult = DialogResult.OK;
                else Toast.Show(this, "That number doesn't match the card. Try again", isError: true);
            };

            Shown += (_, _) => txtNumber.Box.Focus();
            Motion.FadeIn(this);
        }

        // "Are you sure?", then the number, then the cancel. The patient's home and the desk's search both use this
        public static bool TryCancel(Form owner, Appointment appointment)
        {
            var answer = MessageBox.Show(owner,
                $"Are you sure you want to cancel the visit with {appointment.DoctorName} on {appointment.Date:dd MMM, HH:mm}?",
                "Cancel appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return false;

            using var dialog = new CancelVisitDialog(appointment);
            if (dialog.ShowDialog(owner) != DialogResult.OK) return false;

            try
            {
                new AppointmentService(new SqlAppointmentRepository()).Cancel(appointment);
            }
            catch (InvalidOperationException ex)
            {
                Toast.Show(owner, ex.Message, isError: true);
                return false;
            }
            catch (SqlException)
            {
                Toast.Show(owner, "Can't reach the database. Is LocalDB running?", isError: true);
                return false;
            }

            Toast.Show(owner, "Appointment cancelled");
            return true;
        }
    }
}
