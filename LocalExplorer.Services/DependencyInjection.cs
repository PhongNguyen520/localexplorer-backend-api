using LocalExplorer.Services.WorkerServices;
using Microsoft.Extensions.Options;
using Net.payOS;

namespace LocalExplorer.Services
{
	public static class DependencyInjection
	{
		public static void AddServiceConfig(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddServices();
			services.AddAutoMapperConfig();
			services.AddOtherServiceConfig(configuration);
		}

		public static void AddServices(this IServiceCollection services)
		{
			services.AddScoped<IAuthenService, AuthenService>();
			services.AddScoped<RoleManager<IdentityRole<Guid>>>();
			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<IServiceTypeService, ServiceTypeService>();
			services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
			services.AddScoped<IUploadImageService, UploadImageService>();
			services.AddScoped<IBusinessProfileService, BusinessProfileService>();
			services.AddScoped<IPricingPlanService, PricingPlanService>();
			services.AddScoped<IPayOSService, PayOSService>();
			services.AddScoped<IScheduleService, ScheduleService>();
			services.AddScoped<IActivityTypeService, ActivityTypeService>();
			services.AddScoped<IUserAgentService, UserArgentService>();
			services.AddScoped<INotificationService, NotificationService>();
			services.AddScoped<IEventService, EventService>();
			services.AddScoped<IServiceBusinessService, ServiceBusinessService>();
			services.AddScoped<IBookmarkService, BookmarkService>();
			services.AddScoped<ICollectionService, CollectionService>();
			services.AddScoped<IFeedbackService, FeedbackService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<IUserContextService, UserContextService>();
			services.AddHostedService<NotificationBackgroundService>();
			services.AddScoped<IDashboardService, DashboardService>();
			services.AddHttpClient<IAIPlanAnalyzerService, AIPlanAnalyzerService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
            });
        }

		public static void AddAutoMapperConfig(this IServiceCollection services)
		{
			services.AddAutoMapper(typeof(MappingProfile));
		}

		public static void AddOtherServiceConfig(this IServiceCollection services, IConfiguration configuration)
		{
			var account = new Account(
                Environment.GetEnvironmentVariable("CLOUDINARY_NAME") ?? "",
				Environment.GetEnvironmentVariable("CLOUDINARY_APIKEY") ?? "",
                Environment.GetEnvironmentVariable("CLOUDINARY_APISECRET") ?? ""
            );
			var cloudinary = new Cloudinary(account);

			services.AddSingleton(cloudinary);

			services.AddSingleton(sp =>
			{
				var settings = sp.GetRequiredService<IOptions<PayOSSettings>>().Value;
				if (string.IsNullOrEmpty(settings.ClientId) ||
					string.IsNullOrEmpty(settings.ApiKey) ||
					string.IsNullOrEmpty(settings.ChecksumKey))
				{
					throw new InvalidOperationException("PayOS configuration is missing or incomplete");
				}
				return new PayOS(settings.ClientId, settings.ApiKey, settings.ChecksumKey);
			});
		}
	}
}
