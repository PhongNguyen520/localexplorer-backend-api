namespace LocalExplorer.Services.WorkerServices
{
	public class NotificationBackgroundService : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider;
		private readonly ILogger<NotificationBackgroundService> _logger;

		public NotificationBackgroundService(IServiceProvider serviceProvider, ILogger<NotificationBackgroundService> logger)
		{
			_serviceProvider = serviceProvider;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				var now = DateTime.Now;
				var nextRunTime = DateTime.Today.AddHours(16).AddMinutes(22);
				if (now > nextRunTime)
					nextRunTime = nextRunTime.AddDays(1);

				var delay = nextRunTime - now;
				await Task.Delay(delay, stoppingToken);

				await SendBusinessNotifications();
				await SendTravelerNotifications();
                await SendBusinessExpiredNotification();
            }
		}

		private async Task SendBusinessNotifications()
		{
			using var scope = _serviceProvider.CreateScope();
			var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
			await notificationService.SendExpiringSoonNotifications();
			_logger.LogInformation("Đã gửi thông báo");
		}

		private async Task SendTravelerNotifications()
		{
			using var scope = _serviceProvider.CreateScope();
			var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
			await notificationService.SendScheduleStartNotifications();
			_logger.LogInformation("Đã gửi thông báo");
		}

		private async Task SendBusinessExpiredNotification()
		{
            using var scope = _serviceProvider.CreateScope();
            var businessService = scope.ServiceProvider.GetRequiredService<IBusinessProfileService>();
			var request = await businessService.StopBusiness();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
			await notificationService.SendBusinessExpiredNotifications(request);
            _logger.LogInformation("Đã gửi thông báo");
        }
	}
}
