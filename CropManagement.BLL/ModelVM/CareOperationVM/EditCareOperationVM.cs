using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace CropManagement.BLL.ModelVM.CareOperationVM
{
    public class EditCareOperationVM
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Operation type is required")]
        public CareType Type { get; set; }

        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        [MaxLength(500, ErrorMessage = "Notes can't exceed 500 characters")]
        [MinLength(10, ErrorMessage = "Notes must be at least 10 characters")]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Crop is required")]
        public int CropId { get; set; }
    }
}