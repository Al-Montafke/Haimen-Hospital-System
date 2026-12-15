using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace Haimen_Hospital_System
{
    // Reviews are for the people who run the hospital, not the public (A1 design). Built in code, view only
    public class AdminReviewsView : UserControl
    {
        private readonly ListView _ratings = NewList(("Doctor", 240), ("Average stars", 140), ("Reviews", 100));
        private readonly ListView _reviews = NewList(("Doctor", 160), ("Stars", 70), ("Visit", 110), ("Patient", 150), ("Review", 460));

        public AdminReviewsView()
        {
            BackColor = Theme.Background;

            var title = new Label
            {
                Text = "Doctor reviews",
                AutoSize = true,
                Font = Theme.Heading,
                ForeColor = Theme.Text,
                Margin = new Padding(0, 0, 0, 12),
            };

            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // title
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));     // the averages
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));      // every review
            page.Controls.Add(title, 0, 0);
            page.Controls.Add(Card("Average for each doctor", _ratings), 0, 1);
            page.Controls.Add(Card("All reviews, newest visit first (double-click to read one)", _reviews), 0, 2);
            Controls.Add(page);
            Theme.Apply(this);

            ShowReviews();
            _reviews.DoubleClick += (_, _) => OpenReview();
        }

        private static ListView NewList(params (string Title, int Width)[] columns)
        {
            var list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = false,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                Font = Theme.Body,
            };
            foreach (var (title, width) in columns) list.Columns.Add(title, width);
            return list;
        }

        // A white card with a caption above its list
        private static CardPanel Card(string caption, ListView list)
        {
            var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(20, 14, 20, 20) };
            card.Controls.Add(list);   // added first, so it takes the space the caption leaves
            card.Controls.Add(new Label { Text = caption, Dock = DockStyle.Top, Height = 30, Font = Theme.Subheading, BackColor = Color.Transparent });
            return card;
        }

        private void ShowReviews()
        {
            var service = new ReviewService(new SqlReviewRepository(), new SqlAppointmentRepository());

            // Every doctor gets a row, including one nobody has reviewed yet
            var ratings = service.Ratings();
            foreach (var doctor in new SqlDoctorRepository().GetAll())
            {
                bool rated = ratings.TryGetValue(doctor.UserId, out var rating);
                _ratings.Items.Add(new ListViewItem(new[]
                {
                    doctor.Name,
                    rated ? rating.Average.ToString("0.0") : "No reviews",
                    rating.Count.ToString(),
                }));
            }

            foreach (var review in service.NewestFirst())
            {
                var row = new ListViewItem(new[]
                {
                    review.DoctorName,
                    $"{review.Stars} / 5",
                    review.VisitDate?.ToString("dd MMM yyyy") ?? "-",
                    review.PatientName,
                    ReviewService.Preview(review.Description),
                });
                row.Tag = review;   // the row keeps its review, so a double-click can open it
                _reviews.Items.Add(row);
            }
        }

        private void OpenReview()
        {
            if (_reviews.SelectedItems.Count == 0 || _reviews.SelectedItems[0].Tag is not Review review) return;
            MessageBox.Show(
                $"{review.Description}\n\n{review.Stars} of 5 stars for {review.DoctorName}, from {review.PatientName}\nVisit: {review.VisitDate?.ToString("dd MMM yyyy") ?? "-"}",
                "Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
