using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Rpi.Api.Infrastructure;

/// <summary>Documents the temporary X-User-Id header so Swagger UI can send it (Authorize button).</summary>
public class UserIdHeaderOpenApiTransformer : IOpenApiDocumentTransformer
{
    private const string SchemeName = "UserIdHeader";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = HeaderCurrentUser.HeaderName,
            Description = "Temporary stand-in for authentication: the id of the user making the request.",
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = SchemeName }
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes[SchemeName] = scheme;
        document.SecurityRequirements.Add(new OpenApiSecurityRequirement { [scheme] = [] });

        return Task.CompletedTask;
    }
}
