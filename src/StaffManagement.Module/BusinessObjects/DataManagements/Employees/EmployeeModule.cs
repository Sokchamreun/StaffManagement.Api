using Microsoft.Extensions.DependencyInjection;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Services;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees;
public static class EmployeeModule
{
    public static IServiceCollection AddEmployeeRepositoryService(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        return services;
    }
    
    public static IServiceCollection AddEmployeeActionService(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeGetAction, EmployeeGetAction>();
        services.AddScoped<IEmployeeCreateAction, EmployeeCreateAction>();
        services.AddScoped<IEmployeeUpdateAction, EmployeeUpdateAction>();
        services.AddScoped<IEmployeeDeleteAction, EmployeeDeleteAction>();
        services.AddScoped<IEmployeeActionContainer, EmployeeActionContainer>();
        return services;
    }

    public static IServiceCollection AddEmployeeModuleService(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService , EmployeeService>();
        return services;
    }
}
