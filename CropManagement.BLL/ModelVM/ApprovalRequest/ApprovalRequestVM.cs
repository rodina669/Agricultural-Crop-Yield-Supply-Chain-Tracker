using CropManagement.DAL.Enums;

namespace CropManagement.BLL.ModelVM.ApprovalRequest
{
    public class ApprovalRequestVM
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public ApprovalActionType ActionType { get; set; }
        public string? OldValuesJson { get; set; }
        public string? NewValuesJson { get; set; }
        public ApprovalStatus Status { get; set; }

        public string MakerUserId { get; set; } = string.Empty;
        public string? MakerUserName { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? CheckerUserId { get; set; }
        public string? CheckerUserName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }
        public bool CanApprove { get; set; } = true;
    }
}
