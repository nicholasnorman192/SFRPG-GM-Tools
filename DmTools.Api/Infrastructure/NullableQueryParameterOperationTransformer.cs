using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace DmTools.Api.Infrastructure
{
	public class NullableQueryParameterOperationTransformer : IOpenApiOperationTransformer
	{
		public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
		{
			if (operation.Parameters is null)
			{
				return Task.CompletedTask;
			}

			var optionalQueryParameterNames = context.Description.ParameterDescriptions
				.Where(p => p.Source.Id == "Query" && p.ModelMetadata is { IsRequired: false })
				.Select(p => p.Name)
				.ToHashSet(StringComparer.OrdinalIgnoreCase);

			foreach (var parameter in operation.Parameters)
			{
				if (parameter.Name is not null
					&& optionalQueryParameterNames.Contains(parameter.Name)
					&& parameter.Schema is OpenApiSchema { Type: { } type } schema)
				{
					schema.Type = type | JsonSchemaType.Null;
				}
			}

			return Task.CompletedTask;
		}
	}
}
