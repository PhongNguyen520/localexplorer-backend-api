using LocalExplorer.Api.Filters.Swagger;
using LocalExplorer.Api.Hubs;
using LocalExplorer.Core.Base;
using LocalExplorer.Core.Contracts;
using LocalExplorer.Core.Store;
using LocalExplorer.Repositories.Context;
using LocalExplorer.Repositories.Entities;
using LocalExplorer.Services.ServiceSettings;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace LocalExplorer.Api
{
	public static class DependencyInjection
	{
		public static void AddConfig(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddScoped<INotificationSender, NotificationSender>();
			services.AddSwaggerUIAuthentication();
			services.ConfigureIdentity();
			services.AddAuthenticationBearer(configuration);
			services.AddCors();
            services.Configure<MailSettings>(options =>
            {
				options.SmtpServer = Environment.GetEnvironmentVariable("MAIL_SMTP_SERVER") ?? "";
                options.Username = Environment.GetEnvironmentVariable("MAIL_USERNAME") ?? "";
                options.Password = Environment.GetEnvironmentVariable("MAIL_PASSWORD") ?? "";
                options.SenderEmail = Environment.GetEnvironmentVariable("MAIL_SENDERMAIL") ?? "";
                options.SenderName = Environment.GetEnvironmentVariable("MAIL_SENDERNAME") ?? "";
				options.Port = int.Parse(Environment.GetEnvironmentVariable("MAIL_PORT") ?? "");
				options.ConfirmLink = configuration["Application:BaseUrl"] + "/api/authen/confirm-email";
                options.ResetPasswordLink = configuration["Application:BaseUrl"] + "/api/authen/reset-password";
            });
            services.Configure<PayOSSettings>(options =>
            {
                options.ApiKey = Environment.GetEnvironmentVariable("PAYOS_APIKEY") ?? "";
                options.ClientId = Environment.GetEnvironmentVariable("PAYOS_CLIENT_ID") ?? "";
                options.ChecksumKey = Environment.GetEnvironmentVariable("PAYOS_CHECKSUMKEY") ?? "";
            });
        }

		public static void ConfigureIdentity(this IServiceCollection services)
		{
			services.AddIdentity<User, IdentityRole<Guid>>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 8;
				options.Password.RequireNonAlphanumeric = true;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
				options.User.AllowedUserNameCharacters =
				"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
				options.User.RequireUniqueEmail = true;

				//Config SingIn
				options.SignIn.RequireConfirmedPhoneNumber = false;
				options.SignIn.RequireConfirmedEmail = true;

			})
			.AddEntityFrameworkStores<DatabaseContext>()
			.AddDefaultTokenProviders();
		}

		public static void AddAuthenticationBearer(this IServiceCollection services, IConfiguration configuration)
		{

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.SaveToken = true;
				options.RequireHttpsMetadata = false;
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ClockSkew = TimeSpan.Zero,

					ValidAudience = Environment.GetEnvironmentVariable("JWT_VALID_AUDIENCE"),
					ValidIssuer = Environment.GetEnvironmentVariable("JWT_VALID_ISSUER"),
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET")))

				};

				options.Events = new JwtBearerEvents
				{
					OnMessageReceived = context =>
					{
						var path = context.HttpContext.Request.Path;
						if (path.StartsWithSegments("/notificationHub") &&
							context.Request.Query.TryGetValue("access_token", out var accessToken))
						{
							context.Token = accessToken.ToString().Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase).Trim();
						}
						return Task.CompletedTask;
					},
					OnChallenge = async context =>
					{
						context.HandleResponse();

						context.Response.StatusCode = StatusCodes.Status401Unauthorized;
						context.Response.ContentType = "application/json";

						var response = BaseResponse<string>.FailResponse(ErrorMessages.ErrorMessageUnauthorized, HttpStatusCode.Unauthorized);
						var json = JsonSerializer.Serialize(response);

						await context.Response.WriteAsync(json);
					},

					OnForbidden = async context =>
					{
						context.Response.StatusCode = StatusCodes.Status403Forbidden;
						context.Response.ContentType = "application/json";

						var response = BaseResponse<string>.FailResponse(ErrorMessages.ErrorMessageNoPermission, HttpStatusCode.Forbidden);
						var json = JsonSerializer.Serialize(response);

						await context.Response.WriteAsync(json);
					}
				};
			})
			.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
			.AddGoogle("Google", googleOptions =>
			{
				googleOptions.ClientId = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID");
				googleOptions.ClientSecret = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_SECRET");
				googleOptions.CallbackPath = "/signin-google";
				googleOptions.Scope.Add("profile");
				googleOptions.Scope.Add("email");
				googleOptions.SaveTokens = true;
				googleOptions.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;

				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "sub");
				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
				googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
				googleOptions.ClaimActions.MapJsonKey("picture", "picture");
			});
		}

		public static void AddSwaggerUIAuthentication(this IServiceCollection services)
		{
			services.AddSwaggerGen(c =>
			{
				var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
				c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

				c.SwaggerDoc("v1", new OpenApiInfo { Title = "EXE201.LocalExplorer.API", Version = "v1" });

				c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Description = "Enter JWT token: Bearer {token}",
					Name = "Authorization",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.ApiKey,
					BearerFormat = "JWT",
					Scheme = "Bearer"
				});

				c.AddSecurityRequirement(new OpenApiSecurityRequirement
				{
					{
						new OpenApiSecurityScheme
						{
							Reference = new OpenApiReference
							{
								Type = ReferenceType.SecurityScheme,
								Id = "Bearer"
							}
						},
						new string[]{}
					}
				});
				c.SchemaFilter<TimeOnlySchemaFilter>();
			});
		}

		public static void AddCors(this IServiceCollection services)
		{
			services.AddCors(options =>
			{
				options.AddPolicy("AllowSpecificOrigins", policy =>
				{
					policy.WithOrigins("http://localhost:3000")
						  .AllowAnyMethod()
						  .AllowAnyHeader()
						  .AllowCredentials();
				});
			});
		}
	}
}
