using DevExpress.Xpo.DB;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StaffManagement.Core;
using StaffManagement.Domain.Constants;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Infrastructure.Services;

namespace StaffManagement.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfraService(this IServiceCollection services, IConfiguration configuration)
    {
        var (dic, entityTypes) = EntityContainer.GetAsTypeInfo;
        var connectionString = configuration.GetConnectionString(ConnectionStringConstant.APPLICATION);
        DevExpress.Xpo.Session.InTransactionMode = true;
        services.AddXpoCustomSession<SXUnitOfWork>(true, options =>
        options
            .UseConnectionPool(false)
            .UseConnectionString(connectionString)
            .UseThreadSafeDataLayer(true)
            .UseAutoCreationOption(AutoCreateOption.DatabaseAndSchema)
            .UseCustomDictionaryFactory(() =>
            {
                return dic;
            }));
        services.AddScoped<ISXApplicationDbService, SXApplicationDbService>();
        services.AddSingleton<ISXDistributedCacheService, SXNullDistributedCache>();

        return services;
    }
}
