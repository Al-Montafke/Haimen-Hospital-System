using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class FakeReviewRepository : IReviewRepository
    {
        public List<Review> Items { get; } = new();

        public List<Review> GetAll() => Items.ToList();

        public void Add(Review review) => Items.Add(review);
    }
}
