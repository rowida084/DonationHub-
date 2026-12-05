using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Api.OpenApi
{
    public class BearerSecuritySchemeOperationTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(OpenApiOperation operation, 
            OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
        {
            var endPointMetaData = context.Description.ActionDescriptor.EndpointMetadata;

            var allowAnonymous = endPointMetaData.
                OfType< AllowAnonymousAttribute >().Any();

            var authorize = endPointMetaData.
                OfType<AuthorizeAttribute>().Any();

            if (allowAnonymous || !authorize)
            {
                return Task.CompletedTask;
            }
            var bearerScheme = new OpenApiSecuritySchemeReference("Bearer", context.Document);

            operation.Security ??= new List<OpenApiSecurityRequirement>();

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [bearerScheme] = new List<string>()
            });

            return Task.CompletedTask;
        }
    }
}
