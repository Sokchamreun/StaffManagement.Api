using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees;

namespace StaffManagement.Module;

public static class StaffManagementModuler
{
    public static IServiceCollection AddModulerServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddActionServices();
        services.AddRepositoryServices();
        services.AddModuleServices();
        return services;
    }

    private static IServiceCollection AddModuleServices(this IServiceCollection services)
    {
        services.AddEmployeeModuleService();
        return services;
    }

    private static IServiceCollection AddRepositoryServices(this IServiceCollection services)
    {
        services.AddEmployeeRepositoryService();
        return services;
    }

    private static IServiceCollection AddActionServices(this IServiceCollection services)
    {
        services.AddEmployeeActionService();
        return services;
    }
}
