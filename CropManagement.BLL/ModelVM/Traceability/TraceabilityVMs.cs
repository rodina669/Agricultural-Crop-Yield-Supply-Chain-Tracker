namespace CropManagement.BLL.ModelVM
{
    public class TraceabilityDistributorRowVM
    {
        public string DistributorName { get; set; } = "";
        public string DistributorType { get; set; } = "";
        public string Contact { get; set; } = "";
        public decimal Quantity { get; set; }
        public DateTime Date { get; set; }
    }

    public class TraceabilityVM
    {
       
        public int? SelectedHarvestId { get; set; }
        public List<LookupItemVM> Harvests { get; set; } = new();

        
        public bool HasResult { get; set; }

        
        public string FarmName { get; set; } = "";
        public string FarmLocation { get; set; } = "";
        public string FarmOwner { get; set; } = "";
        public decimal FarmArea { get; set; }

        public string CropName { get; set; } = "";
        public DateTime PlantingDate { get; set; }
        public DateTime ExpectedHarvestDate { get; set; }
        public string GrowthStage { get; set; } = "";

        
        public DateTime HarvestDate { get; set; }
        public decimal HarvestQuantity { get; set; }
        public string Unit { get; set; } = "";

        
        public List<TraceabilityDistributorRowVM> Distributors { get; set; } = new();
        public decimal TotalDistributed { get; set; }
        public decimal Remaining { get; set; }
    }
}
