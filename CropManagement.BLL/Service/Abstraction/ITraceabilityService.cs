using CropManagement.BLL.ModelVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface ITraceabilityService
    {
        Task<TraceabilityVM> GetAsync(int? harvestId);
    }
}
