using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Tests
{
    public class FakeWarningRepository : IWarningRepository
    {
        public List<UserWarning> Items { get; } = new();
        public List<UserWarning> GetAll() => Items.OrderByDescending(w => w.SentAt).ToList();
        public void Add(UserWarning warning) => Items.Add(warning);
    }
}
