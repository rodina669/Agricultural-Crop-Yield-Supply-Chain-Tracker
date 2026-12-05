using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IHomeRepo
    {
        int FarmCount();
        int CropCount();
        int CareOperationCount();
        int HarvestCount();
        int DistributorCount();
        int DistributionCount();
        decimal HarvestTotal();
        decimal TotalArea();
        List<Farm> RecentFarms(int take);
        List<HarvestRecord> RecentHarvests(int take);
        List<(string Label, decimal Value)> HarvestByCrop();
        List<(string Label, decimal Value)> HarvestByMonth();
        List<(string Label, decimal Value)> DistributionByDistributor();
        List<(string Label, decimal Value)> CropsByStage();
    }
}
