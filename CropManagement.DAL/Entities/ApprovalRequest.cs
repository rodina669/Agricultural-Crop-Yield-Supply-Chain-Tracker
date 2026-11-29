using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace CropManagement.DAL.Entities
{
    public class ApprovalRequest
    {
        public int Id { get; set; }

        [Required]
        public string EntityName { get; set; } = string.Empty; // "Farm" أو "Crop"

        public int? EntityId { get; set; } // رقم السجل في حالة التعديل أو الحذف

        [Required]
        public ApprovalActionType ActionType { get; set; }

        public string? OldValuesJson { get; set; } // البيانات قبل التعديل
        public string? NewValuesJson { get; set; } // البيانات الجديدة المطلوبة

        [Required]
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        // بيانات المنشئ (Maker)
        [Required]
        public string MakerUserId { get; set; } = string.Empty;
        public string? MakerUserName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // بيانات المراجع (Checker)
        public string? CheckerUserId { get; set; }
        public string? CheckerUserName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }
    }
}
