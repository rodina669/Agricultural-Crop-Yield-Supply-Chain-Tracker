using CropManagement.DAL.Enums;

namespace CropManagement.BLL.ModelVM.HarvestRecordVM
{
    public class DetailsHarvestRecordVM
    {
        public int ID { get; set; }
        public DateTime HarvestDate { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public int CropId { get; set; }
        public CropType CropType { get; set; }
        public string? FarmName { get; set; }
        public string ImageName { get; set; } = "wheat.jpg";
    }
}
