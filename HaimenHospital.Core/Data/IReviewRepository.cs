using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IReviewRepository
    {
        List<Review> GetAll();
        void Add(Review review);
    }
}
