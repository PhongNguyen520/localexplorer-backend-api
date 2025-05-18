using LocalExplorer.Services.Mapping;

namespace LocalExplorer.Services
{
	public static class DependencyInjection
	{
		public static void AddServiceConfig(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddServices();
			services.AddAutoMapperConfig();
			//services.AddOtherServiceConfig(configuration);


			var cloudinarySettings = configuration.GetRequiredSection("Cloudinary");
			var account = new Account(
				cloudinarySettings["CloudName"],
				cloudinarySettings["ApiKey"],
				cloudinarySettings["ApiSecret"]
			);
			var cloudinary = new Cloudinary(account);

			// Đăng ký Cloudinary vào DI container
			services.AddSingleton(cloudinary);
		}



		public static void AddServices(this IServiceCollection services)
		{
			services.AddScoped<IAuthenService, AuthenService>();
			services.AddScoped<RoleManager<IdentityRole<Guid>>>();
			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
		}

		public static void AddAutoMapperConfig(this IServiceCollection services)
		{
			services.AddAutoMapper(typeof(MappingProfile));
		}

		//public static void AddOtherServiceConfig(this IServiceCollection services, IConfiguration configuration)
		//{
		//	services.Configure<AffiliateDomainOptions>(configuration.GetSection("AffiliateDomain"));
		//	services.Configure<MomoOptionModel>(configuration.GetSection("Momo"));
		//	services.Configure<VnPayOptionModel>(configuration.GetSection("VnPay"));
		//}
	}
}
