using HaimenHospital.Core.Models;
using HaimenHospital.Core.Services;

namespace HaimenHospital.Tests
{
    public class AdminServiceTests
    {
        private readonly FakeWarningRepository _warnings = new();
        private readonly FakeInfoRequestRepository _requests = new();
        private readonly AdminService _service;
        private readonly Guid _admin = Guid.NewGuid();
        private readonly Patient _yusuf = new() { Name = "Yusuf Karim" };
        private static readonly DateTime Now = new(2026, 12, 13, 15, 0, 0);

        public AdminServiceTests() => _service = new AdminService(_warnings, _requests);

        [Fact]
        public void SendWarning_SavesItForThatUser()
        {
            _service.SendWarning(_admin, _yusuf, "Missed appointment", "You missed your visit on 1 Dec.", Now);

            var saved = Assert.Single(_warnings.Items);
            Assert.Equal(_yusuf.UserId, saved.UserId);
            Assert.Equal(_admin, saved.AdminId);
        }

        [Fact]
        public void SendWarning_NoUserFound_Throws() =>
            Assert.Throws<InvalidOperationException>(() =>
                _service.SendWarning(_admin, null, "Missed appointment", "You missed your visit on 1 Dec.", Now));

        [Fact]
        public void SendWarning_ToAnAdmin_Throws() =>
            Assert.Throws<InvalidOperationException>(() =>
                _service.SendWarning(_admin, new Admin(), "Missed appointment", "You missed your visit on 1 Dec.", Now));

        [Fact]
        public void SendWarning_ShortMessage_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _service.SendWarning(_admin, _yusuf, "Missed appointment", "Late", Now));
            Assert.Empty(_warnings.Items);
        }

        [Fact]
        public void RequestUpdate_DueDateInThePast_Throws() =>
            Assert.Throws<InvalidOperationException>(() =>
                _service.RequestUpdate(_admin, _yusuf, "Confirm your email", Now.AddDays(-1), Now));

        [Fact]
        public void RequestUpdate_SavesAsPending()
        {
            _service.RequestUpdate(_admin, _yusuf, "Confirm your email", Now.AddDays(7), Now);

            var saved = Assert.Single(_requests.Items);
            Assert.Equal(RequestStatus.Pending, saved.Status);
            Assert.Equal(Now.AddDays(7).Date, saved.DueDate);
        }

        [Fact]
        public void StatusOn_PendingPastItsDueDate_IsOverdue()
        {
            var request = new InfoUpdateRequest { DueDate = new DateTime(2026, 12, 10), Status = RequestStatus.Pending };

            Assert.Equal(RequestStatus.Overdue, AdminService.StatusOn(request, Now));
            Assert.Equal(RequestStatus.Pending, AdminService.StatusOn(request, new DateTime(2026, 12, 9)));
        }
    }
}
