using CropManagement.BLL.ModelVM.Reports;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IReportsService
    {
        FarmReportVM GetReport(int? farmId, int? year);
    }
}
