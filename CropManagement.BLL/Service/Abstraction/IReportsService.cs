using CropManagement.BLL.ModelVM.Reports;
using CropManagement.DAL.Enums;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IReportsService
    {
        ReportsVM GetReport(DateTime? from, DateTime? to, int? farmId, CropType? cropType, string? range);
    }
}
