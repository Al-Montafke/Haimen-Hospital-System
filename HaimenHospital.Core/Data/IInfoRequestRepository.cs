using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Data
{
    public interface IInfoRequestRepository
    {
        List<InfoUpdateRequest> GetAll();   // newest first
        void Add(InfoUpdateRequest request);
    }
}
