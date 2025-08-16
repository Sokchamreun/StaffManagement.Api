using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using StaffManagement.Security.Services;
using StaffManagement.Domain.Interfaces.Security;

namespace StaffManagement.Security;

public static class SecurityModule
{
    public static IServiceCollection AddSecurityService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ISXSecuritySystem, SXSecuritySystem>();
        services.AddScoped<ISXAuthorizationService, SXAuthorizationService>();
        return services;
    }
}
