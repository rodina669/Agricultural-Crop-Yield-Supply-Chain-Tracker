using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace CropManagement.DAL.Entities
{
    public class ApprovalRequest
    {
        public int Id { get; set; }

        [Required]
        public string EntityName { get; set; } = string.Empty; 

        public int? EntityId { get; set; } 

        [Required]
        public ApprovalActionType ActionType { get; set; }

        public string? OldValuesJson { get; set; } 
        public string? NewValuesJson { get; set; } 

        [Required]
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        [Required]
        public string MakerUserId { get; set; } = string.Empty;
        public string? MakerUserName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? CheckerUserId { get; set; }
        public string? CheckerUserName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }
    }
}
