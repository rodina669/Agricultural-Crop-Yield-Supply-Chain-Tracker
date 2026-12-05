using CropManagement.DAL.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.PL.Controllers
{
    [Authorize]
    public class SearchController : Controller
    {
        private readonly CropManagementDbContext _db;

        public SearchController(CropManagementDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Quick(string? q)
        {
            var term = (q ?? string.Empty).Trim();
            if (term.Length < 2) return Json(Array.Empty<object>());

            var results = new List<object>();

            var farms = await _db.Farms
                .Where(f => f.Name.Contains(term) || f.Location.Contains(term) || f.Owner.Contains(term))
                .OrderByDescending(f => f.ID)
                .Take(4)
                .Select(f => new { f.ID, f.Name, f.Location })
                .ToListAsync();
            results.AddRange(farms.Select(f => (object)new
            {
                type = "Farm",
                id = f.ID,
                title = f.Name,
                subtitle = f.Location,
                url = Url.Action("Details", "Farm", new { id = f.ID }),
                image = Url.Content("~/images/hero.jpg")
            }));

            var crops = await _db.Crops
                .Include(c => c.Farm)
                .Where(c => c.CropType.ToString().Contains(term) || (c.Farm != null && c.Farm.Name.Contains(term)))
                .OrderByDescending(c => c.ID)
                .Take(4)
                .Select(c => new { c.ID, c.CropType, FarmName = c.Farm != null ? c.Farm.Name : "" })
                .ToListAsync();
            results.AddRange(crops.Select(c => (object)new
            {
                type = "Crop",
                id = c.ID,
                title = c.CropType.ToString(),
                subtitle = c.FarmName,
                url = Url.Action("Details", "Crop", new { id = c.ID }),
                image = Url.Content("~/images/leaves.png")
            }));

            var harvests = await _db.HarvestRecords
                .Include(h => h.Crop)
                .ThenInclude(c => c.Farm)
                .Where(h => h.Unit.Contains(term)
                    || h.Crop.CropType.ToString().Contains(term)
                    || (h.Crop.Farm != null && h.Crop.Farm.Name.Contains(term)))
                .OrderByDescending(h => h.HarvestDate)
                .Take(4)
                .Select(h => new
                {
                    h.ID,
                    Crop = h.Crop.CropType.ToString(),
                    Farm = h.Crop.Farm != null ? h.Crop.Farm.Name : "",
                    h.HarvestDate
                })
                .ToListAsync();
            results.AddRange(harvests.Select(h => (object)new
            {
                type = "Harvest",
                id = h.ID,
                title = h.Crop + " harvest",
                subtitle = h.Farm + " · " + h.HarvestDate.ToString("yyyy-MM-dd"),
                url = Url.Action("Details", "HarvestRecords", new { id = h.ID }),
                image = Url.Content("~/images/hero.jpg")
            }));

            var distributors = await _db.Distributors
                .Where(d => d.Name.Contains(term) || d.Contact.Contains(term) || d.Type.ToString().Contains(term))
                .OrderByDescending(d => d.ID)
                .Take(4)
                .Select(d => new { d.ID, d.Name, d.Contact })
                .ToListAsync();
            results.AddRange(distributors.Select(d => (object)new
            {
                type = "Distributor",
                id = d.ID,
                title = d.Name,
                subtitle = d.Contact,
                url = Url.Action("Details", "Distributors", new { id = d.ID }),
                image = Url.Content("~/images/sprayer.jpg")
            }));

            return Json(results.Take(10));
        }
    }
}
