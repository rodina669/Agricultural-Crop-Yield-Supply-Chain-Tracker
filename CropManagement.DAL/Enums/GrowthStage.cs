
using System.ComponentModel.DataAnnotations;

namespace CropManagement.DAL.Enums
{
    public enum GrowthStage
    {
        Planted,
        Growing,
        Flowering,
        [Display(Name = "Ready to Harvest")]
        ReadyToHarvest,
        Harvested
    }
}
