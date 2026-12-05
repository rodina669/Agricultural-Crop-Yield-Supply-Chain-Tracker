using System.Text;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CropManagement.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IReportsService _service;
        public ReportsController(IReportsService service) { _service = service; }

        public IActionResult Index(DateTime? from, DateTime? to, int? farmId, CropType? cropType, string? range)
            => View(_service.GetReport(from, to, farmId, cropType, range));

        [HttpGet]
        public IActionResult ExportCsv(DateTime? from, DateTime? to, int? farmId, CropType? cropType, string? range)
        {
            var report = _service.GetReport(from, to, farmId, cropType, range);
            var csv = new StringBuilder();
            csv.AppendLine("CropType,Lots,ProductionTons,SharePercent");
            foreach (var row in report.CropShares)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    Csv(row.CropType), row.Lots.ToString(), row.Quantity.ToString("0.##"), row.Share.ToString("0")
                }));
            }
            csv.AppendLine();
            csv.AppendLine("Farm,Area,Crops,ProductionTons,PerFeddan");
            foreach (var row in report.FarmPerformance)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    Csv(row.Name), row.Area.ToString("0.##"), row.Crops.ToString(),
                    row.Quantity.ToString("0.##"), row.PerFeddan.ToString("0.##")
                }));
            }
            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "reports.csv");
        }

        private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
