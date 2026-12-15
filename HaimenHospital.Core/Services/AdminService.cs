using HaimenHospital.Core.Data;
using HaimenHospital.Core.Models;

namespace HaimenHospital.Core.Services
{
    // What the admin sends to users: warnings, and requests to update their information
    public class AdminService
    {
        private readonly IWarningRepository _warnings;
        private readonly IInfoRequestRepository _requests;

        public AdminService(IWarningRepository warnings, IInfoRequestRepository requests)
        {
            _warnings = warnings;
            _requests = requests;
        }

        public UserWarning SendWarning(Guid adminId, User? target, string reason, string message, DateTime now)
        {
            if (target is null)
                throw new InvalidOperationException("Search for the user first");
            if (target.Role == Role.Admin)
                throw new InvalidOperationException("Warnings are for patients and staff, not admins");
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("Choose a reason");
            if (message.Trim().Length is < 10 or > 1000)
                throw new InvalidOperationException("Write a message of 10 to 1000 characters");

            var warning = new UserWarning
            {
                AdminId = adminId,
                UserId = target.UserId,
                Reason = reason,
                Message = message.Trim(),
                SentAt = now,
            };
            _warnings.Add(warning);
            return warning;
        }

        public InfoUpdateRequest RequestUpdate(Guid adminId, User? target, string subject, DateTime due, DateTime now)
        {
            if (target is null)
                throw new InvalidOperationException("Search for the user first");
            if (string.IsNullOrWhiteSpace(subject) || subject.Trim().Length > 200)
                throw new InvalidOperationException("Enter a subject of up to 200 characters");
            if (due.Date < now.Date)
                throw new InvalidOperationException("The due date can't be in the past");

            var request = new InfoUpdateRequest
            {
                AdminId = adminId,
                UserId = target.UserId,
                Subject = subject.Trim(),
                RequestedAt = now,
                DueDate = due.Date,
                Status = RequestStatus.Pending,
            };
            _requests.Add(request);
            return request;
        }

        public List<UserWarning> AllWarnings() => _warnings.GetAll();
        public List<InfoUpdateRequest> AllRequests() => _requests.GetAll();

        public List<UserWarning> WarningsFor(Guid userId) =>
            _warnings.GetAll().Where(w => w.UserId == userId).ToList();

        public List<InfoUpdateRequest> OpenRequestsFor(Guid userId) =>
            _requests.GetAll().Where(r => r.UserId == userId && r.Status != RequestStatus.Completed).ToList();

        // Overdue isn't saved: a pending request whose due date has passed is shown as overdue
        public static RequestStatus StatusOn(InfoUpdateRequest request, DateTime today) =>
            request.Status == RequestStatus.Pending && request.DueDate.Date < today.Date
                ? RequestStatus.Overdue
                : request.Status;
    }
}
