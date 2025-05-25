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
			services.AddScoped<IScheduleService, ScheduleService>();
			services.AddScoped<IActivityTypeService, ActivityTypeService>();	
		}

		public static void AddAutoMapperConfig(this IServiceCollection services)
		{
			services.AddAutoMapper(typeof(MappingProfile));
		}

		public static void AddOtherServiceConfig(this IServiceCollection services, IConfiguration configuration)
		{
			var cloudinarySettings = configuration.GetRequiredSection("CloudinarySettings");
			var account = new Account(
				cloudinarySettings["CloudName"],
				cloudinarySettings["ApiKey"],
				cloudinarySettings["ApiSecret"]
			);
			var cloudinary = new Cloudinary(account);

			services.AddSingleton(cloudinary);
		}
	}
}
