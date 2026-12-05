
namespace CropManagement.BLL.ModelVM.Farms
{
    public class GetAllFarmVM
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public string Owner { get; set; } = string.Empty;
        public string ImageName { get; set; } = "hero.jpg";
    }
}
