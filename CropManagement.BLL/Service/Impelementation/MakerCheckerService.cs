using System.Text.Json;
using System.Data;
using CropManagement.BLL.ModelVM.ApprovalRequest;
using CropManagement.BLL.Interfaces;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.BLL.Service.Impelementation
{
    public class MakerCheckerService : IMakerCheckerService
    {
        private readonly IApprovalRequestRepo _approvalRepo;
        private readonly IFarmService _farmService;
        private readonly CropManagementDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notifier;
        private readonly IEmailService _emailService;

        public MakerCheckerService(
            IApprovalRequestRepo approvalRepo,
            IFarmService farmService,
            CropManagementDbContext context,
            UserManager<ApplicationUser> userManager,
            INotificationService notifier,
            IEmailService emailService)
        {
            _approvalRepo = approvalRepo;
            _farmService = farmService;
            _context = context;
            _userManager = userManager;
            _notifier = notifier;
            _emailService = emailService;
        }

        public async Task<(bool, string?)> SubmitRequestAsync<TOld, TNew>(
            string entityName,
            int? entityId,
            ApprovalActionType actionType,
            TOld? oldEntity,
            TNew? newEntity,
            string makerUserId,
            string? makerUserName)
        {
            try
            {
                if (!string.Equals(entityName, "Farm", StringComparison.Ordinal))
                    return (false, "Only farm changes can be submitted for approval.");

                await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                if (entityId.HasValue)
                {
                    var hasPendingRequest = await _approvalRepo.HasPendingAsync("Farm", entityId.Value);
                    if (hasPendingRequest)
                        return (false, "This farm already has a pending approval request.");
                }

                var request = new ApprovalRequest
                {
                    EntityName = entityName,
                    EntityId = entityId,
                    ActionType = actionType,
                    OldValuesJson = oldEntity != null ? JsonSerializer.Serialize(oldEntity) : null,
                    NewValuesJson = newEntity != null ? JsonSerializer.Serialize(newEntity) : null,
                    Status = ApprovalStatus.Pending,
                    MakerUserId = makerUserId,
                    MakerUserName = makerUserName,
                    CreatedAt = DateTime.UtcNow
                };

                await _approvalRepo.AddAsync(request);
                var administrators = await _userManager.GetUsersInRoleAsync("Admin");
                if (administrators.Count == 0)
                    return (false, "The request was not submitted because no administrator account exists.");

                var action = actionType.ToString().ToLowerInvariant();
                _context.Notifications.AddRange(administrators.Select(admin => new Notification
                {
                    RecipientUserId = admin.Id,
                    Title = "Farm approval requested",
                    Message = $"{makerUserName ?? "An employee"} submitted a farm {action} request.",
                    CreatedOn = DateTime.UtcNow
                }));
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await PushAndEmailAsync(administrators, "Farm approval requested",
                    $"{makerUserName ?? "An employee"} submitted a farm {action} request.");
                await _notifier.PushDashboardChangedAsync();
                return (true, "Request submitted for review.");
            }
            catch (Exception ex)
            {
                return (false, $"Could not submit the request: {ex.Message}");
            }
        }

        public async Task<List<ApprovalRequestVM>> GetAllRequestsAsync()
        {
            var requests = await _approvalRepo.GetByEntityAsync("Farm");
            return requests.Select(MapToVM).ToList();
        }

        public async Task<List<ApprovalRequestVM>> GetMyRequestsAsync(string makerUserId)
        {
            var requests = await _approvalRepo.GetByEntityAsync("Farm");
            return requests
                .Where(r => r.MakerUserId == makerUserId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(MapToVM)
                .ToList();
        }

        public Task<int> GetPendingFarmRequestCountAsync()
        {
            return _approvalRepo.CountPendingAsync("Farm");
        }

        public async Task<ApprovalRequestVM?> GetRequestByIdAsync(int id)
        {
            var item = await _approvalRepo.GetByIdAsync(id);
            if (item == null || item.EntityName != "Farm")
                return null;

            var viewModel = MapToVM(item);
            if (item.ActionType != ApprovalActionType.Create && item.EntityId.HasValue)
            {
                var farm = _farmService.Details(item.EntityId.Value);
                viewModel.CanApprove = farm.Item1 != true && farm.Item3 != null;
            }

            return viewModel;
        }

        public async Task<(bool, string?)> ApproveRequestAsync(int requestId, string checkerUserId, string? checkerUserName)
        {
            var request = await _approvalRepo.GetByIdAsync(requestId);
            if (request == null) return (false, "Request not found.");
            if (request.Status != ApprovalStatus.Pending) return (false, "This request has already been reviewed.");

            if (request.MakerUserId == checkerUserId)
                return (false, "You cannot approve a request you created yourself (Maker-Checker rule).");

            try
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                var (isSuccess, errorMessage) = ExecuteEntityAction(request);
                if (!isSuccess)
                    return (false, errorMessage ?? "The change could not be applied.");

                request.Status = ApprovalStatus.Approved;
                request.CheckerUserId = checkerUserId;
                request.CheckerUserName = checkerUserName;
                request.ReviewedAt = DateTime.UtcNow;

                await _approvalRepo.UpdateAsync(request);
                _context.Notifications.Add(new Notification
                {
                    RecipientUserId = request.MakerUserId,
                    Title = "Farm request approved",
                    Message = $"Your farm {request.ActionType.ToString().ToLowerInvariant()} request was approved by {checkerUserName ?? "an administrator"}.",
                    CreatedOn = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await NotifyMakerAsync(request, "Farm request approved",
                    $"Your farm {request.ActionType.ToString().ToLowerInvariant()} request was approved by {checkerUserName ?? "an administrator"}.");
                await _notifier.PushDashboardChangedAsync();
                return (true, "Request approved and the change was applied.");
            }
            catch (Exception ex)
            {
                return (false, $"Error while applying the change: {ex.Message}");
            }
        }

        public async Task<(bool, string?)> RejectRequestAsync(int requestId, string checkerUserId, string? checkerUserName, string? reason)
        {
            var request = await _approvalRepo.GetByIdAsync(requestId);
            if (request == null) return (false, "Request not found.");
            if (request.Status != ApprovalStatus.Pending) return (false, "This request has already been reviewed.");
            if (request.MakerUserId == checkerUserId)
                return (false, "You cannot reject a request you created yourself (Maker-Checker rule).");

            var rejectionReason = string.IsNullOrWhiteSpace(reason) ? "No reason provided." : reason.Trim();

            try
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                request.Status = ApprovalStatus.Rejected;
                request.CheckerUserId = checkerUserId;
                request.CheckerUserName = checkerUserName;
                request.ReviewedAt = DateTime.UtcNow;
                request.RejectionReason = rejectionReason;

                await _approvalRepo.UpdateAsync(request);
                _context.Notifications.Add(new Notification
                {
                    RecipientUserId = request.MakerUserId,
                    Title = "Farm request rejected",
                    Message = $"Your farm {request.ActionType.ToString().ToLowerInvariant()} request was rejected: {rejectionReason}",
                    CreatedOn = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await NotifyMakerAsync(request, "Farm request rejected",
                    $"Your farm {request.ActionType.ToString().ToLowerInvariant()} request was rejected: {rejectionReason}");
                await _notifier.PushDashboardChangedAsync();
                return (true, "Request rejected.");
            }
            catch (Exception ex)
            {
                return (false, $"Error while rejecting the request: {ex.Message}");
            }
        }

        // Live push (SignalR) + Gmail. Failures here must never fail the approval flow.
        private async Task PushAndEmailAsync(IEnumerable<ApplicationUser> users, string title, string message)
        {
            var recipients = users.ToList();
            await _notifier.PushToUsersAsync(recipients.Select(u => u.Id), title, message);

            foreach (var user in recipients.Where(u => !string.IsNullOrWhiteSpace(u.Email)))
            {
                try
                {
                    await _emailService.SendAsync(user.Email!, $"AgriChain - {title}",
                        $"<p>Hello <b>{System.Net.WebUtility.HtmlEncode(user.FullName)}</b>,</p>" +
                        EmailTemplate.Callout(System.Net.WebUtility.HtmlEncode(message)));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Email] {ex.Message}");
                }
            }
        }

        private async Task NotifyMakerAsync(ApprovalRequest request, string title, string message)
        {
            var maker = await _userManager.FindByIdAsync(request.MakerUserId);
            if (maker == null) return;
            await PushAndEmailAsync(new[] { maker }, title, message);
        }

        private (bool, string?) ExecuteEntityAction(ApprovalRequest request)
        {
            if (request.EntityName == "Farm")
            {
                if (request.ActionType == ApprovalActionType.Create && request.NewValuesJson != null)
                {
                    var vm = JsonSerializer.Deserialize<CreateFarmVM>(request.NewValuesJson);
                    if (vm == null) return (false, "Invalid farm data.");
                    var res = _farmService.Creat(vm);
                    return (res.Item1 != true, res.Item2);
                }
                if (request.ActionType == ApprovalActionType.Update && request.NewValuesJson != null && request.EntityId.HasValue)
                {
                    var vm = JsonSerializer.Deserialize<EditFarmVM>(request.NewValuesJson);
                    if (vm == null) return (false, "Invalid update data.");
                    var res = _farmService.Edit(vm, request.EntityId.Value);
                    return (res.Item1 != true, res.Item2);
                }
                if (request.ActionType == ApprovalActionType.Delete && request.EntityId.HasValue)
                {
                    var vm = request.OldValuesJson != null
                        ? JsonSerializer.Deserialize<DeleteFarmVM>(request.OldValuesJson) ?? new DeleteFarmVM()
                        : new DeleteFarmVM();
                    var res = _farmService.Delet(vm, request.EntityId.Value);
                    return (res.Item1 != true, res.Item2);
                }
            }
            return (false, "Unsupported entity or action.");
        }

        private ApprovalRequestVM MapToVM(ApprovalRequest r)
        {
            return new ApprovalRequestVM
            {
                Id = r.Id,
                EntityName = r.EntityName,
                EntityId = r.EntityId,
                ActionType = r.ActionType,
                OldValuesJson = r.OldValuesJson,
                NewValuesJson = r.NewValuesJson,
                Status = r.Status,
                MakerUserId = r.MakerUserId,
                MakerUserName = r.MakerUserName,
                CreatedAt = r.CreatedAt,
                CheckerUserId = r.CheckerUserId,
                CheckerUserName = r.CheckerUserName,
                ReviewedAt = r.ReviewedAt,
                RejectionReason = r.RejectionReason
            };
        }
    }
}
