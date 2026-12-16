using CropManagement.BLL.Service.Abstraction;

namespace CropManagement.PL.Services
{
    /// <summary>
    /// Background job: every few hours it checks which crops are due (or overdue) for harvest
    /// and notifies the administrators (bell + SignalR + Gmail).
    /// </summary>
    public class HarvestReminderWorker : BackgroundService
    {
        private static readonly TimeSpan StartDelay = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<HarvestReminderWorker> _logger;

        public HarvestReminderWorker(IServiceScopeFactory scopeFactory, ILogger<HarvestReminderWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try { await Task.Delay(StartDelay, stoppingToken); }
            catch (OperationCanceledException) { return; }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var insights = scope.ServiceProvider.GetRequiredService<IInsightsService>();
                    var created = await insights.SendHarvestRemindersAsync();
                    if (created > 0)
                        _logger.LogInformation("[HarvestReminder] {Count} new reminder(s) sent.", created);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[HarvestReminder] check failed");
                }

                try { await Task.Delay(Interval, stoppingToken); }
                catch (OperationCanceledException) { break; }
            }
        }
    }
}
