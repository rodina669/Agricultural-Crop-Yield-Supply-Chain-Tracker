using CropManagement.BLL.ModelVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IMapService
    {
        Task<List<MapMarkerVM>> GetMarkersAsync();
        Task<List<MapLineVM>> GetLinesAsync();
    }
}