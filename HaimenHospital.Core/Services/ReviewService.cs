using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    public class ReviewService
    {
        private readonly IReviewRepository _reviews;
        private readonly IAppointmentRepository _appointments;

        public ReviewService(IReviewRepository reviews, IAppointmentRepository appointments)
        {
            _reviews = reviews;
            _appointments = appointments;
        }

        public Review Submit(Guid patientId, Guid doctorId, int stars, string description)
        {
            if (stars is < 1 or > 5)
                throw new InvalidOperationException("Choose from 1 to 5 stars");
            if (description.Trim().Length is < 100 or > 1000)
                throw new InvalidOperationException("Write a review of 100 to 1000 characters");

            bool hadVisit = _appointments.GetForPatient(patientId)
                .Any(a => a.DoctorId == doctorId && a.Status == AppointmentStatus.Completed);
            if (!hadVisit)
                throw new InvalidOperationException("You can review a doctor after a completed visit");

            var review = new Review
            {
                PatientId = patientId,
                DoctorId = doctorId,
                Stars = stars,
                Description = description.Trim(),
            };
            _reviews.Add(review);
            return review;
        }

        // The admin's list. The table has no review date, so "newest" goes by the visit being reviewed
        public List<Review> NewestFirst() =>
            _reviews.GetAll()
                .OrderByDescending(r => r.VisitDate)
                .ToList();

        // The start of a review, on one line, for a list row
        public static string Preview(string description)
        {
            string line = description.ReplaceLineEndings(" ").Trim();
            return line.Length <= 60 ? line : line[..60].TrimEnd() + "...";
        }

        // Average stars and number of reviews for each doctor, looked up by the doctor's id
        public Dictionary<Guid, (double Average, int Count)> Ratings() =>
            _reviews.GetAll()
                .GroupBy(r => r.DoctorId)
                .ToDictionary(g => g.Key, g => (g.Average(r => r.Stars), g.Count()));
    }
}
