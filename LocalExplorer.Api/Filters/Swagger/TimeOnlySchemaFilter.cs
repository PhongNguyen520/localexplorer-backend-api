using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace LocalExplorer.Api.Filters.Swagger
{
	public class TimeOnlySchemaFilter : ISchemaFilter
	{
		public void Apply(OpenApiSchema schema, SchemaFilterContext context)
		{
			if (context.Type == typeof(TimeOnly))
			{
				schema.Type = "string";
				schema.Format = "HH:mm";
				schema.Example = new Microsoft.OpenApi.Any.OpenApiString("08:45");
			}
		}
	}

}
