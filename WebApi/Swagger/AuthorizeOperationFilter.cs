using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebAPI.Swagger;

public sealed class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var controller = method.DeclaringType;
        var allowsAnonymous = Attribute.IsDefined(method, typeof(AllowAnonymousAttribute), inherit: true)
            || (controller is not null
                && Attribute.IsDefined(controller, typeof(AllowAnonymousAttribute), inherit: true));
        if (allowsAnonymous)
        {
            return;
        }

        var requiresAuthorization = Attribute.IsDefined(method, typeof(AuthorizeAttribute), inherit: true)
            || (controller is not null
                && Attribute.IsDefined(controller, typeof(AuthorizeAttribute), inherit: true));
        if (!requiresAuthorization)
        {
            return;
        }

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        });
    }
}
