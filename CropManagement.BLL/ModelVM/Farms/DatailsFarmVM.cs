


namespace CropManagement.BLL.ModelVM.Farms
{
    public class DatailsFarmVM
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public string Owner { get; set; } = string.Empty;
        public string ImageName { get; set; } = "hero.jpg";

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
    }
}
