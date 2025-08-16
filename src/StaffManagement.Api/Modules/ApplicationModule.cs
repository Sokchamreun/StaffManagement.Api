using System.Security.Authentication;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asp.Versioning;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using StaffManagement.Domain.Localizes;
using StaffManagement.Infrastructure;
using StaffManagement.Security;
using StaffManagement.Api.Handlers;
using StaffManagement.Api.Localizes;
using StaffManagement.Module;

namespace StaffManagement.Api.Modules;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfigurationManager configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddSwaggerService();
        services.AddControllers(options =>
        {
            options.Filters.Add<SXExceptionFilter>();
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.WriteIndented = true;
            options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault | JsonIgnoreCondition.WhenWritingNull;
        });
        //.ConfigureApiBehaviorOptions(options =>
        //{
        //    options.InvalidModelStateResponseFactory = (actionContext) =>
        //    {
        //        throw new Exception(string.Join(Environment.NewLine, actionContext.ModelState.Values.SelectMany(m => m.Errors.Select(e => e.ErrorMessage))));
        //    };
        //});
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll",
                builder => { builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); });
        });
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });
        services.AddHttpContextAccessor();
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0); // Default version
            options.AssumeDefaultVersionWhenUnspecified = true; // Assume default version if not specified
            options.ReportApiVersions = true; // Report supported versions in the response header
            options.ApiVersionReader = ApiVersionReader.Combine(
                //new QueryStringApiVersionReader("api-version"), // Read version from query string
                new HeaderApiVersionReader("x-api-version") // Read version from header
            );
        })
        .AddApiExplorer(options =>
        {
            // Optional: Add API explorer for Swagger/OpenAPI support
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // Set localization resources path
        services.AddLocalization(options => options.ResourcesPath = "LocalizationResources");
        services.AddSingleton<ISXLocalization, SXLocalization>();
        services.AddSecurityService(configuration);
        services.AddInfraService(configuration);
        services.AddModulerServices(configuration);

        services.AddHealthChecks().AddCheck<ApplicationDbHealthCheck>("application_db_healthcheck",
            tags: ["database", "application_db_healthcheck"]);
        services.AddSingleton(new ApplicationDbHealthCheck(configuration, 150));

        return services;
    }

    public static IWebHostBuilder AddWebHost(this IWebHostBuilder hostBuilder)
    {
        hostBuilder.ConfigureKestrel(serverOptions =>
        {
            // Limit 100MB Payload
            serverOptions.Limits.MaxRequestBodySize = 100 * 1024 * 1024;
            serverOptions.Limits.MinRequestBodyDataRate = new MinDataRate(100, TimeSpan.FromSeconds(10));
            serverOptions.Limits.MinResponseDataRate = new MinDataRate(100, TimeSpan.FromSeconds(10));
            serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
            serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(2);
            serverOptions.ConfigureHttpsDefaults(listenOptions =>
            {
                listenOptions.SslProtocols = SslProtocols.Tls12;
            });
        });
        //.UseUrls("http://*:801");
        return hostBuilder;
    }
}
