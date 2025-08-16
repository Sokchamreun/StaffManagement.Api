using DevExpress.Xpo.DB;
using DevExpress.Xpo;
using Microsoft.Extensions.Configuration;
using StaffManagement.Core;
using StaffManagement.Domain.Constants;

namespace StaffManagement.Infrastructure.Utils;

public class DataLayerUtil
{
    public static IDataLayer CreateDataLayer(IConfiguration configuration, AutoCreateOption createOption = AutoCreateOption.DatabaseAndSchema)
    {
        var (dic, entityTypes) = EntityContainer.GetAsTypeInfo;
        var connectionString = configuration.GetConnectionString(ConnectionStringConstant.APPLICATION);

        XpoDefault.Session = null;

        using (IDataLayer dataLayer = XpoDefault.GetDataLayer(connectionString, dic, createOption))
        {
            dataLayer.UpdateSchema(doNotCreateIfFirstTableNotExist: false, [.. entityTypes]);
        }

        IDataStore connectionProvider = XpoDefault.GetConnectionProvider(XpoDefault.GetConnectionPoolString(connectionString), createOption);

        return new ThreadSafeDataLayer(dic, connectionProvider);
    }
}
