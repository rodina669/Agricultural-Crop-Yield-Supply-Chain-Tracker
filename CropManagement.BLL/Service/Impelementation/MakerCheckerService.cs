using System.Text.Json;
using CropManagement.BLL.ModelVM.ApprovalRequest;
using CropManagement.BLL.ModelVM.Crops;
using CropManagement.BLL.ModelVM.Farms;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class MakerCheckerService : IMakerCheckerService
    {
        private readonly IApprovalRequestRepo _approvalRepo;
        private readonly IFarmService _farmService;
        private readonly ICropService _cropService;

        public MakerCheckerService(
            IApprovalRequestRepo approvalRepo,
            IFarmService farmService,
            ICropService cropService)
        {
            _approvalRepo = approvalRepo;
            _farmService = farmService;
            _cropService = cropService;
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
                    CreatedAt = DateTime.Now
                };

                await _approvalRepo.AddAsync(request);
                return (true, "Request submitted for review.");
            }
            catch (Exception ex)
            {
                return (false, $"Could not submit the request: {ex.Message}");
            }
        }

        public async Task<List<ApprovalRequestVM>> GetPendingRequestsAsync()
        {
            var list = await _approvalRepo.GetAllPendingAsync();
            return list.Select(MapToVM).ToList();
        }

        public async Task<List<ApprovalRequestVM>> GetMyRequestsAsync(string makerUserId)
        {
            var list = await _approvalRepo.GetByMakerIdAsync(makerUserId);
            return list.Select(MapToVM).ToList();
        }

        public async Task<ApprovalRequestVM?> GetRequestByIdAsync(int id)
        {
            var item = await _approvalRepo.GetByIdAsync(id);
            return item == null ? null : MapToVM(item);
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
                var (isSuccess, errorMessage) = ExecuteEntityAction(request);
                if (!isSuccess)
                    return (false, errorMessage ?? "The change could not be applied.");

                request.Status = ApprovalStatus.Approved;
                request.CheckerUserId = checkerUserId;
                request.CheckerUserName = checkerUserName;
                request.ReviewedAt = DateTime.Now;

                await _approvalRepo.UpdateAsync(request);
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

            if (string.IsNullOrWhiteSpace(reason))
                return (false, "Please write a rejection reason.");

            request.Status = ApprovalStatus.Rejected;
            request.CheckerUserId = checkerUserId;
            request.CheckerUserName = checkerUserName;
            request.ReviewedAt = DateTime.Now;
            request.RejectionReason = reason;

            await _approvalRepo.UpdateAsync(request);
            return (true, "Request rejected.");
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
            else if (request.EntityName == "Crop")
            {
                if (request.ActionType == ApprovalActionType.Create && request.NewValuesJson != null)
                {
                    var vm = JsonSerializer.Deserialize<CreatCropVM>(request.NewValuesJson);
                    if (vm == null) return (false, "Invalid crop data.");
                    var res = _cropService.Creat(vm);
                    return (res.Item1 != true, res.Item2);
                }
                if (request.ActionType == ApprovalActionType.Update && request.NewValuesJson != null && request.EntityId.HasValue)
                {
                    var vm = JsonSerializer.Deserialize<EditCropVM>(request.NewValuesJson);
                    if (vm == null) return (false, "Invalid update data.");
                    var res = _cropService.Edit(vm, request.EntityId.Value);
                    return (res.Item1 != true, res.Item2);
                }
                if (request.ActionType == ApprovalActionType.Delete && request.EntityId.HasValue)
                {
                    var vm = request.OldValuesJson != null
                        ? JsonSerializer.Deserialize<DeleteCropVM>(request.OldValuesJson) ?? new DeleteCropVM()
                        : new DeleteCropVM();
                    var res = _cropService.Delet(vm, request.EntityId.Value);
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
