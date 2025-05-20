
using LocalExplorer.Repositories;
using LocalExplorer.Services;
using LocalExplorer.Services.EmailSettings;
using System.Text.Json.Serialization;

namespace LocalExplorer.Api
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.
			builder.Configuration
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
				.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
				.AddEnvironmentVariables();
			builder.Services.AddControllers()
				.AddJsonOptions(options =>
				{
					options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
				});

			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();
			builder.Services.AddConfig(builder.Configuration);
			builder.Services.AddServiceConfig(builder.Configuration);
			builder.Services.AddRepositoryConfig(builder.Configuration);
			builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

			builder.Services.AddSwaggerGen(c =>
			{
				c.UseInlineDefinitionsForEnums();
			});


			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
