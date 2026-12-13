using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class ReviewServiceTests
    {
        private readonly FakeReviewRepository _reviews = new();
        private readonly FakeAppointmentRepository _appointments = new();
        private readonly ReviewService _service;
        private readonly Guid _sara = Guid.NewGuid();
        private readonly Guid _doctor = Guid.NewGuid();
        private const string Detail = "The doctor listened carefully, explained my test results in plain words and answered every question I had.";

        public ReviewServiceTests() => _service = new ReviewService(_reviews, _appointments);

        private void CompletedVisit()
        {
            var visit = new Appointment { PatientId = _sara, DoctorId = _doctor, Date = new DateTime(2026, 11, 30, 9, 0, 0) };
            visit.Complete();
            _appointments.Items.Add(visit);
        }

        [Fact]
        public void Submit_AfterCompletedVisit_Saves()
        {
            CompletedVisit();

            _service.Submit(_sara, _doctor, 4, Detail);

            var saved = Assert.Single(_reviews.Items);
            Assert.Equal(4, saved.Stars);
            Assert.Equal(_doctor, saved.DoctorId);
        }

        [Fact]
        public void Submit_OnlyABookedVisit_Throws()
        {
            _appointments.Items.Add(new Appointment { PatientId = _sara, DoctorId = _doctor, Date = new DateTime(2026, 12, 14, 9, 0, 0) });

            Assert.Throws<InvalidOperationException>(() => _service.Submit(_sara, _doctor, 4, Detail));
            Assert.Empty(_reviews.Items);
        }

        [Fact]
        public void Submit_NoStarsChosen_Throws()
        {
            CompletedVisit();
            Assert.Throws<InvalidOperationException>(() => _service.Submit(_sara, _doctor, 0, Detail));
        }

        [Fact]
        public void Submit_DescriptionUnder100Characters_Throws()
        {
            CompletedVisit();
            Assert.Throws<InvalidOperationException>(() => _service.Submit(_sara, _doctor, 4, "Listened carefully"));
        }

        [Fact]
        public void Ratings_AveragesEachDoctorSeparately()
        {
            var other = Guid.NewGuid();
            _reviews.Items.Add(new Review { DoctorId = _doctor, Stars = 5 });
            _reviews.Items.Add(new Review { DoctorId = _doctor, Stars = 4 });
            _reviews.Items.Add(new Review { DoctorId = other, Stars = 2 });

            var ratings = _service.Ratings();

            Assert.Equal((4.5, 2), ratings[_doctor]);
            Assert.Equal((2.0, 1), ratings[other]);
        }
    }
}
