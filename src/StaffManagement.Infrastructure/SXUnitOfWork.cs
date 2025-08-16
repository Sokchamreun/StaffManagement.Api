using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using System.ComponentModel;

namespace StaffManagement.Infrastructure;

public class SXUnitOfWork : UnitOfWork
{
    public SXUnitOfWork(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }

    public SXUnitOfWork(IContainer container) : base(container)
    {
    }

    public SXUnitOfWork(XPDictionary dictionary) : base(dictionary)
    {
    }

    public SXUnitOfWork(IServiceProvider serviceProvider, IContainer container) : base(serviceProvider, container)
    {
    }

    public SXUnitOfWork(IServiceProvider serviceProvider, XPDictionary dictionary) : base(serviceProvider, dictionary)
    {
    }

    public SXUnitOfWork(IDataLayer layer, params IDisposable[] disposeOnDisconnect) : base(layer, disposeOnDisconnect)
    {
    }

    public SXUnitOfWork(IObjectLayer layer, params IDisposable[] disposeOnDisconnect) : base(layer, disposeOnDisconnect)
    {
    }

    public SXUnitOfWork(IServiceProvider serviceProvider, IDataLayer layer, params IDisposable[] disposeOnDisconnect) : base(serviceProvider, layer, disposeOnDisconnect)
    {
    }

    public SXUnitOfWork(IServiceProvider serviceProvider, IObjectLayer layer, params IDisposable[] disposeOnDisconnect) : base(serviceProvider, layer, disposeOnDisconnect)
    {
    }
}
