using CropManagement.DAL.Enums;

namespace CropManagement.BLL.ModelVM.Reports
{
    public class FarmOptionVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CropShareRow
    {
        public string CropType { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public int Lots { get; set; }
        public decimal Share { get; set; }
    }

    public class FarmPerformanceRow
    {
        public string Name { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public int Crops { get; set; }
        public decimal Quantity { get; set; }
        public decimal PerFeddan { get; set; }
        public decimal SharePercent { get; set; }
    }

    public class DistributionTypeRow
    {
        public string Label { get; set; } = string.Empty;
        public int Records { get; set; }
        public decimal Quantity { get; set; }
    }

    public class ReportsVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int? FarmId { get; set; }
        public CropType? Crop { get; set; }
        public string Range { get; set; } = "365";

        public List<FarmOptionVM> Farms { get; set; } = new();
        public List<CropType> CropTypes { get; set; } = new();

        public decimal TotalProduction { get; set; }
        public int HarvestRecords { get; set; }
        public decimal AverageYield { get; set; }
        public decimal Distributed { get; set; }
        public int DistributionRecords { get; set; }
        public decimal TotalArea { get; set; }

        public List<string> MonthLabels { get; set; } = new();
        public List<decimal> MonthProduction { get; set; } = new();
        public List<decimal> MonthDistribution { get; set; } = new();

        public List<CropShareRow> CropShares { get; set; } = new();
        public List<FarmPerformanceRow> FarmPerformance { get; set; } = new();
        public List<DistributionTypeRow> DistributionTypes { get; set; } = new();
    }
}
