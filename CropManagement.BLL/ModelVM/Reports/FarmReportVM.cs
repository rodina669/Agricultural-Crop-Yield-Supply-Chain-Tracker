namespace CropManagement.BLL.ModelVM.Reports
{
    public class FarmOptionVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class FarmReportVM
    {
        public int? FarmId { get; set; }
        public int Year { get; set; }
        public decimal Area { get; set; }
        public List<FarmOptionVM> Farms { get; set; } = new();
        public List<CropTotalRow> CropTotals { get; set; } = new();
        public List<DistributionRow> DistributionBreakdown { get; set; } = new();
        public List<CropInProgressRow> CropsInProgress { get; set; } = new();
    }

    public record CropTotalRow(CropType CropType, string Unit, decimal TotalQuantity, decimal? PerArea);
    public record DistributionRow(string DistributorName, DistributorType Type, string Unit, decimal Quantity);
    public record CropInProgressRow(string FarmName, CropType CropType, GrowthStage Stage, DateTime PlantingDate, DateTime ExpectedHarvestDate);
}
