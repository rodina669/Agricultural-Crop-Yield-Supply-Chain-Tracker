using CropManagement.BLL.ModelVM.ApprovalRequest;
using CropManagement.DAL.Enums;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IMakerCheckerService
    {
        Task<(bool, string?)> SubmitRequestAsync<TOld, TNew>(
            string entityName,
            int? entityId,
            ApprovalActionType actionType,
            TOld? oldEntity,
            TNew? newEntity,
            string makerUserId,
            string? makerUserName);

        Task<List<ApprovalRequestVM>> GetAllRequestsAsync();
        Task<List<ApprovalRequestVM>> GetMyRequestsAsync(string makerUserId);
        Task<int> GetPendingFarmRequestCountAsync();
        Task<ApprovalRequestVM?> GetRequestByIdAsync(int id);
        Task<(bool, string?)> ApproveRequestAsync(int requestId, string checkerUserId, string? checkerUserName);
        Task<(bool, string?)> RejectRequestAsync(int requestId, string checkerUserId, string? checkerUserName, string? reason);
    }
}
