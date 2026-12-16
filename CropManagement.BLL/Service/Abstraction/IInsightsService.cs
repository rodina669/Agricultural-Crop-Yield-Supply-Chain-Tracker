using CropManagement.BLL.ModelVM.Insights;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IInsightsService
    {
        /// <summary>Harvest alerts, expected production and data anomalies (read-only).</summary>
        Task<InsightsVM> GetInsightsAsync();

        /// <summary>
        /// Notifies the administrators (bell + live push + email) about harvests that are due soon or overdue.
        /// Returns how many NEW reminders were created (reminders already sent today are skipped).
        /// </summary>
        Task<int> SendHarvestRemindersAsync();
    }
}
