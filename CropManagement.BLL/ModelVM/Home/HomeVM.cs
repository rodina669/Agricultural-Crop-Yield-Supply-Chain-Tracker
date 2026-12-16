using CropManagement.BLL.ModelVM.Dashboard;

namespace CropManagement.BLL.ModelVM.Home
{
    public class RecentFarmVM
    {
        public int ID { get; set; }
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public decimal Area { get; set; }
        public string ImageName { get; set; } = "hero.jpg";
    }

    public class RecentHarvestVM
    {
        public int ID { get; set; }
        public string CropType { get; set; } = "";
        public string ImageName { get; set; } = "wheat.jpg";
        public string FarmName { get; set; } = "";
        public DateTime HarvestDate { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = "";
    }

    public class ActivityVM
    {
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public string Icon { get; set; } = "bell";
        public DateTime CreatedOn { get; set; }
    }

    public class HomeVM
    {
        public int FarmCount { get; set; }
        public int CropCount { get; set; }
        public int CareOperationCount { get; set; }
        public int HarvestCount { get; set; }
        public int DistributorCount { get; set; }
        public int DistributionCount { get; set; }
        public int PendingApprovals { get; set; }
        public int TotalUsers { get; set; }
        public int BlockedUsers { get; set; }
        public int PartnerTypes { get; set; }
        public decimal HarvestTotal { get; set; }
        public decimal TotalArea { get; set; }
        public decimal HarvestThisMonth { get; set; }
        public CropManagement.BLL.ModelVM.Insights.InsightsVM Insights { get; set; } = new();
        public List<RecentFarmVM> RecentFarms { get; set; } = new();
        public List<RecentHarvestVM> RecentHarvests { get; set; } = new();
        public List<ActivityVM> RecentActivities { get; set; } = new();
        public ChartDataVM HarvestByCrop { get; set; } = new();
        public ChartDataVM HarvestByMonth { get; set; } = new();
        public ChartDataVM DistributionByMonth { get; set; } = new();
        public ChartDataVM DistributionByDistributor { get; set; } = new();
        public ChartDataVM CropsByStage { get; set; } = new();
        public ChartDataVM CropsByType { get; set; } = new();
    }
}
