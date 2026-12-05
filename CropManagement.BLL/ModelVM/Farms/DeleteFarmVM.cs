

namespace CropManagement.BLL.ModelVM.Farms
{
    public class DeleteFarmVM
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public string Owner { get; set; } = string.Empty;
    }
}
