using CropManagement.DAL.Enums;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IReportsRepo
    {
        int GetDefaultYear();
        decimal GetArea(int? farmId);
        List<(CropType CropType, string Unit, decimal Total)> GetCropTotals(int year, int? farmId);
        List<(string Name, DistributorType Type, string Unit, decimal Qty)> GetDistribution(int year, int? farmId);
        List<(string FarmName, CropType CropType, GrowthStage Stage, DateTime PlantingDate, DateTime ExpectedHarvestDate)> GetCropsInProgress(int? farmId);
        List<(int Id, string Name)> GetFarmOptions();
    }
}
