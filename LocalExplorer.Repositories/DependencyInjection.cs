using LocalExplorer.Repositories.Cache;

namespace LocalExplorer.Repositories
{
	public static class DependencyInjection
	{
		public static void AddRepositoryConfig(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddDbContext<DatabaseContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("MyDB")));
			services.AddScoped<IUnitOfWork, UnitOfWork>();
			services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
			services.AddSingleton<ICacheService, RedisCacheService>();
        }
    }
}
