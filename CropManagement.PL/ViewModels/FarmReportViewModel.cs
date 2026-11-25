using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CropManagement.PL.ViewModels
{
    public class FarmReportViewModel
    {
        public int? FarmId { get; set; }
        public int Year { get; set; }
        public List<SelectListItem> Farms { get; set; } = new();

        public decimal Area { get; set; }

        public List<CropTotalRow> CropTotals { get; set; } = new();
        public List<DistributionRow> DistributionBreakdown { get; set; } = new();
        public List<CropInProgressRow> CropsInProgress { get; set; } = new();
    }

    public record CropTotalRow(CropType CropType, string Unit, decimal TotalQuantity, decimal? PerArea);

    public record DistributionRow(string DistributorName, DistributorType Type, string Unit, decimal Quantity);

    public record CropInProgressRow(string FarmName, CropType CropType, GrowthStage Stage, DateTime PlantingDate, DateTime ExpectedHarvestDate);
}
