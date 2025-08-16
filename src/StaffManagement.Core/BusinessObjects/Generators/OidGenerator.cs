using DevExpress.Xpo;
using StaffManagement.Domain.Constants;
using StaffManagement.Domain.Interfaces.Records;

namespace StaffManagement.Core.BusinessObjects.Generators;

[Persistent(TableNameConstant.OID_GENERATOR)]
public class OidGenerator : XPBaseObject, ISXRecordKey
{
    public OidGenerator(Session session) : base(session)
    {
    }

    [Key(true), Persistent(PropertyNameConstant.REF_ID)]
    public Guid Id
    {
        get => GetPropertyValue<Guid>(nameof(Id));
        set => SetPropertyValue(nameof(Id), value);
    }

    [Size(254)]
    [Persistent(PropertyNameConstant.TYPE)]
    public string Type
    {
        get => GetPropertyValue<string>(nameof(Type));
        set => SetPropertyValue(nameof(Type), value);
    }

    [Size(254)]
    [Persistent(PropertyNameConstant.PREFIX)]
    public string Prefix
    {
        get => GetPropertyValue<string>(nameof(Prefix));
        set => SetPropertyValue(nameof(Prefix), value);
    }

    [Persistent(PropertyNameConstant.OID)]
    public int Oid
    {
        get => GetPropertyValue<int>(nameof(Oid));
        set => SetPropertyValue(nameof(Oid), value);
    }
}
