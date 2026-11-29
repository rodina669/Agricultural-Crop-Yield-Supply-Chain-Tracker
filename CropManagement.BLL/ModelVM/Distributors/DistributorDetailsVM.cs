using CropManagement.DAL.Enums;

namespace CropManagement.BLL.ModelVM
{
    public class DistributionRowVM
    {
        public string CropName { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public DateTime Date { get; set; }
    }

    public class DistributorDetailsVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DistributorType Type { get; set; }
        public string Contact { get; set; }
        public List<DistributionRowVM> Distributions { get; set; } = new();
    }
}
