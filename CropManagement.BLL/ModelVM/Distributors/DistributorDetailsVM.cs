using CropManagement.DAL.Enums;

namespace CropManagement.BLL.ModelVM
{
    public class DistributionRowVM
    {
        public string CropName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }

    public class DistributorDetailsVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DistributorType Type { get; set; }
        public string Contact { get; set; } = string.Empty;
        public string ImageName { get; set; } = "market.jpg";
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public List<DistributionRowVM> Distributions { get; set; } = new();
    }
}
