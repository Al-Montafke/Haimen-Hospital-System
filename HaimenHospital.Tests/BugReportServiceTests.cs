using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class BugReportServiceTests
    {
        private readonly FakeBugReportRepository _repo = new();
        private readonly BugReportService _service;
        private readonly Guid _sara = Guid.NewGuid();
        private static readonly DateTime Now = new(2026, 12, 13, 16, 0, 0);

        public BugReportServiceTests() => _service = new BugReportService(_repo);

        [Fact]
        public void Report_500CharactersOrMore_SavesAsOpen()
        {
            _service.Report(_sara, new string('a', 500), Now);

            var saved = Assert.Single(_repo.Items);
            Assert.Equal(BugStatus.Open, saved.Status);
            Assert.Equal(_sara, saved.ReporterId);
        }

        [Fact]
        public void Report_Under500Characters_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _service.Report(_sara, new string('a', 499), Now));
            Assert.Empty(_repo.Items);
        }

        [Fact]
        public void Report_SpacesDontCountTowardsTheMinimum() =>
            Assert.Throws<InvalidOperationException>(() => _service.Report(_sara, new string('a', 450) + new string(' ', 100), Now));

        [Fact]
        public void Report_Over2000Characters_Throws() =>
            Assert.Throws<InvalidOperationException>(() => _service.Report(_sara, new string('a', 2001), Now));
    }
}
