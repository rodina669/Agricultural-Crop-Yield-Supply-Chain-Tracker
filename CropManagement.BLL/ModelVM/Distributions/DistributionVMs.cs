using System.ComponentModel.DataAnnotations;

namespace CropManagement.BLL.ModelVM
{

    public class LookupItemVM
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
    }
    public class DistributionVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a harvest")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a harvest")]
        public int HarvestRecordId { get; set; }

        [Required(ErrorMessage = "Please select a distributor")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a distributor")]
        public int DistributorId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.01, 100000000, ErrorMessage = "Quantity must be greater than zero")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; } = DateTime.Today;

        public string ImageName { get; set; } = "truck.jpg";

        public List<LookupItemVM>? Harvests { get; set; }
        public List<LookupItemVM>? Distributors { get; set; }
    }


    public class DistributionListVM
    {
        public int Id { get; set; }
        public int HarvestRecordId { get; set; }
        public int DistributorId { get; set; }
        public string CropName { get; set; } = "";
        public string FarmName { get; set; } = "";
        public string DistributorName { get; set; } = "";
        public string DistributorType { get; set; } = "";
        public string DistributorContact { get; set; } = "";
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = "";
        public DateTime Date { get; set; }
        public decimal HarvestTotal { get; set; }
        public decimal HarvestRemaining { get; set; }
        public string ImageName { get; set; } = "truck.jpg";
    }
}