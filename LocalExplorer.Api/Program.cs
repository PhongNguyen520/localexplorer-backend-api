using LocalExplorer.Api.Hubs;
using LocalExplorer.Core.Base;
using LocalExplorer.Core.Utils;
using LocalExplorer.Repositories;
using LocalExplorer.Repositories.Context;
using LocalExplorer.Services;
using LocalExplorer.Services.Interfaces;
using LocalExplorer.Services.Services;
using LocalExplorer.Services.ServiceSettings;
using LocalExplorer.Services.WorkerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using DotNetEnv;

namespace LocalExplorer.Api
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);
            // Load biến môi trường từ .env
            Env.Load();
            // Add services to the container.
            builder.Configuration
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
				.AddEnvironmentVariables();
            builder.Services.Configure<HostOptions>(opts =>
            {
                opts.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
            });
            builder.Services.AddControllers()
				.AddJsonOptions(options =>
				{
					options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
					options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
					options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverter());
				});

			// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();
			builder.Services.AddConfig(builder.Configuration);
			builder.Services.AddServiceConfig(builder.Configuration);
			builder.Services.AddRepositoryConfig(builder.Configuration);


			builder.Services.AddSignalR();

			builder.Services.AddHttpContextAccessor();
			builder.Services.AddHostedService<NotificationBackgroundService>();
			builder.Services.AddSingleton<IUserIdProvider, NameUserIdProvider>();
			builder.Services.AddHttpClient<IAIPlanAnalyzerService, AIPlanAnalyzerService>();


			builder.Services.AddRateLimiter(options =>
			{
				options.AddFixedWindowLimiter("fixed", opt =>
				{
					opt.PermitLimit = 4;
					opt.Window = TimeSpan.FromSeconds(10);
					opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
					opt.QueueLimit = 2;
					opt.AutoReplenishment = true;
				});
			});

			// Catch Model.Valid
			builder.Services.Configure<ApiBehaviorOptions>(options =>
			{
				options.InvalidModelStateResponseFactory = context =>
				{
					var errorMessages = context.ModelState
							.Where(e => e.Value.Errors.Count > 0)
							.SelectMany(e => e.Value.Errors)
							.Select(err => err.ErrorMessage)
							.ToList();

					var message = string.Join(" | ", errorMessages);

					var response = BaseResponse<object>.FailResponse(message);

					var result = new ObjectResult(response)
					{
						StatusCode = StatusCodes.Status400BadRequest
					};

					return result;
				};
			});


			#region Configure 3rd party service
			builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
			builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));
			builder.Services.Configure<PayOSSettings>(builder.Configuration.GetSection("PayOSSettings"));
			#endregion

			builder.Services.AddSwaggerGen(c =>
			{
				c.UseInlineDefinitionsForEnums();
			});


			var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<DatabaseContext>();
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                }
            }
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
            {
				app.UseSwagger();
				app.UseSwaggerUI(c =>
				{
					c.SwaggerEndpoint("/swagger/v1/swagger.json", "LocalExplorer.API v1");
					c.InjectJavascript("/swagger-authtoken.js");
                    c.DisplayRequestDuration();
                });
            }

            app.UseCors("AllowSpecificOrigins");

			//app.UseHttpsRedirection();
			app.UseAuthentication();
			app.UseAuthorization();

			app.MapControllers();
			app.MapHub<NotificationHub>("/notificationHub");
			app.UseRateLimiter();
			//app.UseFixedLimit();

			app.UseStaticFiles();
			app.Run();
		}
	}
}
