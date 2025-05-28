namespace LocalExplorer.Api.Middlewares
{
	public class FixedLimitMiddleware
	{
		private readonly RequestDelegate _next;

		private static readonly Dictionary<string, int> _requestCounts = new();

		public FixedLimitMiddleware(RequestDelegate next)
		{
			_next = next;
		}
		public async Task InvokeAsync(HttpContext context)
		{

			var ip = context.Connection.RemoteIpAddress?.ToString();
			if (ip != null && _requestCounts.GetValueOrDefault(ip) > 100)
			{
				context.Response.StatusCode = 429;
				await context.Response.WriteAsJsonAsync(new { Error = StatusCodes.Status429TooManyRequests });
				return;
			}

			_requestCounts[ip] = _requestCounts.GetValueOrDefault(ip, 0) + 1;

			await _next(context);
		}
	}

	public static class FixedLimitMiddlewareExtensions
	{
		public static IApplicationBuilder UseFixedLimit(this IApplicationBuilder app)
		{
			return app.UseMiddleware<FixedLimitMiddleware>();
		}
	}
}
