using Microsoft.OpenApi.Models;

namespace StaffManagement.Api.Modules;

public static class SwaggerModule
{
    public static IServiceCollection AddSwaggerService(this IServiceCollection services)
    {
        return services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Staff Management", Version = "v1" });
            c.SwaggerDoc("v2", new OpenApiInfo { Title = "Staff Management", Version = "v2" });

            // JWT Security
            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "JWT Authentication",
                Description = "Enter JWT Bearer token **_only_**",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference { Id = "Bearer", Type = ReferenceType.SecurityScheme }
            };

            // Accept-Language Header
            var localization = new OpenApiSecurityScheme
            {
                Name = "Accept-Language",
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Description = "Specify the language for localization (e.g.km-KH , en-US)",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Accept-Language" }
            };

            c.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
            c.AddSecurityDefinition(localization.Reference.Id, localization);
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                { securityScheme, Array.Empty<string>() },
                { localization, Array.Empty<string>() }
            });
        });
    }
}
