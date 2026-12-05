namespace CropManagement.BLL.ModelVM.Dashboard
{
    public class ChartDataVM
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> Values { get; set; } = new();
    }

    public class DashboardVM
    {
        public int Farms { get; set; }
        public int ActiveCrops { get; set; }
        public decimal HarvestThisYear { get; set; }
        public decimal TotalDistributed { get; set; }
        public ChartDataVM HarvestByCrop { get; set; } = new();
        public ChartDataVM HarvestByMonth { get; set; } = new();
        public ChartDataVM DistributionByMonth { get; set; } = new();
        public ChartDataVM DistributionByDistributor { get; set; } = new();
        public ChartDataVM CropsByStage { get; set; } = new();
    }
}
