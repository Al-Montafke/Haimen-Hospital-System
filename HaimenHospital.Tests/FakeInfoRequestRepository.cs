using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class FakeInfoRequestRepository : IInfoRequestRepository
    {
        public List<InfoUpdateRequest> Items { get; } = new();
        public List<InfoUpdateRequest> GetAll() => Items.OrderByDescending(r => r.RequestedAt).ToList();
        public void Add(InfoUpdateRequest request) => Items.Add(request);
    }
}
