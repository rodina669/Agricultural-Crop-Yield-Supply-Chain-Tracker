using System.Net;
using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using CropManagement.DAL.Repo.Abstraction;

namespace CropManagement.BLL.Service.Impelementation
{
    public class MapService : IMapService
    {
        private readonly IMapRepo _repo;

        public MapService(IMapRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<MapMarkerVM>> GetMarkersAsync()
        {
            var markers = new List<MapMarkerVM>();

            foreach (var f in await _repo.GetFarmsWithCoordinatesAsync())
            {
                
                var active = (f.Crops ?? new())
                    .Where(c => c.GrowthStage != GrowthStage.Harvested)
                    .Select(c => c.CropType.ToString())
                    .ToList();

                markers.Add(new MapMarkerVM
                {
                    Kind = "farm",
                    Name = f.Name,
                    Lat = (double)f.Latitude!.Value,
                    Lng = (double)f.Longitude!.Value,
                    Details = $"Area: {f.Area:0.##} feddan<br/>Active crops: " +
                              (active.Any() ? string.Join(", ", active) : "none")
                });
            }

            foreach (var d in await _repo.GetDistributorsWithCoordinatesAsync())
            {
                markers.Add(new MapMarkerVM
                {
                    Kind = "distributor",
                    Name = d.Name,
                    Lat = (double)d.Latitude!.Value,
                    Lng = (double)d.Longitude!.Value,
                    Details = $"Type: {d.Type}<br/>Contact: {WebUtility.HtmlEncode(d.Contact)}"
                });
            }

            return markers;
        }
        public async Task<List<MapLineVM>> GetLinesAsync()
        {
            var list = await _repo.GetDistributionsForLinesAsync();
            return list.Select(d =>
            {
                var farm = d.HarvestRecord.Crop.Farm;
                return new MapLineVM
                {
                    FromLat = (double)farm.Latitude!.Value,
                    FromLng = (double)farm.Longitude!.Value,
                    ToLat = (double)d.Distributor.Latitude!.Value,
                    ToLng = (double)d.Distributor.Longitude!.Value,
                    Quantity = (double)d.Quantity,
                    Label = $"{WebUtility.HtmlEncode(farm.Name)} → {WebUtility.HtmlEncode(d.Distributor.Name)}<br/>" +
                            $"{d.HarvestRecord.Crop.CropType}: {d.Quantity:0.##} {d.HarvestRecord.Unit}"
                };
            }).ToList();
        }
    }
}