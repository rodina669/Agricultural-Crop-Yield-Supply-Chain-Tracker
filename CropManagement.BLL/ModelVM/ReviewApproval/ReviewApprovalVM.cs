using System.ComponentModel.DataAnnotations;

namespace CropManagement.BLL.ModelVM.ReviewApproval
{
    public class ReviewApprovalVM
    {
        public int RequestId { get; set; }
        public bool IsApproved { get; set; }

        [Display(Name = "Rejection reason")]
        public string? RejectionReason { get; set; }
    }
}
