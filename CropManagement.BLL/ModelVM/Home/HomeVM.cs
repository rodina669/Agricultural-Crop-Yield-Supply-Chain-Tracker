namespace CropManagement.BLL.ModelVM.Home
{
    public class RecentFarmVM
    {
        public int ID { get; set; }
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public decimal Area { get; set; }
    }

    public class RecentHarvestVM
    {
        public int ID { get; set; }
        public string CropType { get; set; } = "";
        public DateTime HarvestDate { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = "";
    }

    public class HomeVM
    {
        public int FarmCount { get; set; }
        public int CropCount { get; set; }
        public int CareOperationCount { get; set; }
        public int HarvestCount { get; set; }
        public decimal HarvestTotal { get; set; }
        public decimal TotalArea { get; set; }
        public List<RecentFarmVM> RecentFarms { get; set; } = new();
        public List<RecentHarvestVM> RecentHarvests { get; set; } = new();
    }
}
