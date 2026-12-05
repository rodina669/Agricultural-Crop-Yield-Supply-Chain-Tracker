
using CropManagement.DAL.Enums;

namespace CropManagement.BLL.ModelVM.CareOperationVM
{
    public class DetailsCareOperationVM
    {
        public int ID { get; set; }
        public CareType Type { get; set; }
        public DateTime Date { get; set; }
        public string? Notes { get; set; }
        public int CropId { get; set; }
        public CropType CropType { get; set; }
        public string? FarmName { get; set; }
        public string CropImageName { get; set; } = "wheat.jpg";
        public string FarmImageName { get; set; } = "hero.jpg";
    }
}