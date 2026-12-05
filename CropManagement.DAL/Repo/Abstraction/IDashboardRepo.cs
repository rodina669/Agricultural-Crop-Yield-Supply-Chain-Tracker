namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IDashboardRepo
    {
        int FarmCount();
        int ActiveCropCount();
        decimal HarvestThisYear();
        decimal TotalDistributed();
        List<(string Label, decimal Value)> HarvestByCrop();
        List<(string Label, decimal Value)> HarvestByMonth();
        List<(string Label, decimal Value)> DistributionByMonth();
        List<(string Label, decimal Value)> DistributionByDistributor();
        List<(string Label, decimal Value)> CropsByStage();
    }
}
