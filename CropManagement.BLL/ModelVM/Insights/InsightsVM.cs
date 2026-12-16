namespace CropManagement.BLL.ModelVM.Insights
{
    public class HarvestAlertVM
    {
        public int CropId { get; set; }
        public string CropName { get; set; } = "";
        public string FarmName { get; set; } = "";
        public DateTime ExpectedDate { get; set; }
        /// <summary>Negative when the expected harvest date has passed.</summary>
        public int DaysLeft { get; set; }
        public bool IsOverdue => DaysLeft < 0;
    }

    public class ForecastRowVM
    {
        public string CropName { get; set; } = "";
        public int OpenCrops { get; set; }
        public int PastHarvests { get; set; }
        public decimal AvgPerHarvest { get; set; }
        public decimal ExpectedTotal { get; set; }
        public string Unit { get; set; } = "";
    }

    public class AnomalyVM
    {
        public string Title { get; set; } = "";
        public string Detail { get; set; } = "";
        /// <summary>"high" or "medium".</summary>
        public string Severity { get; set; } = "medium";
        public int HarvestId { get; set; }
    }

    public class InsightsVM
    {
        public List<HarvestAlertVM> Alerts { get; set; } = new();
        public List<ForecastRowVM> Forecast { get; set; } = new();
        public List<AnomalyVM> Anomalies { get; set; } = new();
    }
}
