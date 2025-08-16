using DevExpress.Xpo;
using System.Reflection;
using StaffManagement.Core.ValueConverters;
using StaffManagement.Domain.Interfaces.Records;
using StaffManagement.Domain.Constants;
using StaffManagement.Domain;
using StaffManagement.Domain.Extensions;
using StaffManagement.Domain.Attributes;

namespace StaffManagement.Core.BusinessObjects;

[NonPersistent]
public class CoreBase : XPCustomObject, ISXRecord
{
    public CoreBase(Session session) : base(session)
    {
    }

    [Persistent(PropertyNameConstant.REF_ID), Key(true), Indexed]
    public Guid Id
    {
        get => GetPropertyValue<Guid>(nameof(Id));
        set => SetPropertyValue(nameof(Id), value);
    }

    [Persistent(PropertyNameConstant.CREATE_AT)]
    public DateTime CreatedAt
    {
        get { return GetPropertyValue<DateTime>(nameof(CreatedAt)); }
        set { SetPropertyValue(nameof(CreatedAt), value); }
    }

    [Persistent(PropertyNameConstant.CREATE_BY_ID)]
    public Guid? CreatedById
    {
        get => GetPropertyValue<Guid>(nameof(CreatedById));
        set => SetPropertyValue(nameof(CreatedById), value);
    }

    [Persistent(PropertyNameConstant.CREATE_BY)]
    public string CreateBy
    {
        get => GetPropertyValue<string>(nameof(CreateBy));
        set => SetPropertyValue(nameof(CreateBy), value);
    }

    [Persistent(PropertyNameConstant.UPDATED_AT)]
    public DateTime? UpdatedAt
    {
        get { return GetPropertyValue<DateTime?>(nameof(UpdatedAt)); }
        set { SetPropertyValue(nameof(UpdatedAt), value); }
    }

    [Persistent(PropertyNameConstant.UPDATED_BY_ID)]
    public Guid? UpdatedById
    {
        get => GetPropertyValue<Guid?>(nameof(UpdatedById));
        set => SetPropertyValue(nameof(UpdatedById), value);
    }

    [Persistent(PropertyNameConstant.UPDATED_BY)]
    public string UpdatedBy
    {
        get => GetPropertyValue<string>(nameof(UpdatedBy));
        set => SetPropertyValue(nameof(UpdatedBy), value);
    }

    [Persistent(PropertyNameConstant.DELETE_AT)]
    public DateTime? DeletedAt
    {
        get => GetPropertyValue<DateTime?>(nameof(DeletedAt));
        set => SetPropertyValue(nameof(DeletedAt), value);
    }

    [Persistent(PropertyNameConstant.DELETE_BY_ID)]
    public Guid? DeletedById
    {
        get => GetPropertyValue<Guid?>(nameof(DeletedById));
        set => SetPropertyValue(nameof(DeletedById), value);
    }

    [Persistent(PropertyNameConstant.DELETE_BY)]
    public string DeletedBy
    {
        get => GetPropertyValue<string>(nameof(DeletedBy));
        set => SetPropertyValue(nameof(DeletedBy), value);
    }

    [Persistent(PropertyNameConstant.RECORD_STATUS)]
    [ValueConverter(typeof(EnumValueConverter<RecordStatus>))]
    public RecordStatus RecordStatus
    {
        get => GetPropertyValue<RecordStatus>(nameof(RecordStatus));
        set => SetPropertyValue(nameof(RecordStatus), value);
    }

    [NonPersistent]
    public bool IsNewObject => Session.IsObjectsLoading == false && Session.IsNewObject(this);

    [NonPersistent]
    public string TableName => ClassInfo.Table.Name;

    [Persistent(PropertyNameConstant.VERSION)]
    public int Version
    {
        get => GetPropertyValue<int>(nameof(Version));
        set => SetPropertyValue(nameof(Version), value);
    }

    public override void AfterConstruction()
    {
        base.AfterConstruction();
        Id = XpoDefault.NewGuid();
    }

    protected override void OnSaving()
    {
        base.OnSaving();
        ++Version;

        if (Session.IsNewObject(this))
        {
            RecordStatus = RecordStatus.Active;
            var date = DateTime.Now;
            CreatedAt = date;
            UpdatedAt = date;
        }
        else
        {
            UpdatedAt = DateTime.Now;
        }
    }

    protected override void OnDeleting()
    {
        base.OnDeleting();
        DeletedAt = DateTime.Now;
        RecordStatus = RecordStatus.Delete;
    }

    public override string ToString()
    {
        var classAttribute = GetType().FindAttribute<SXDisplayPropertyAttribute>();
        if (classAttribute == null)
        {
            return base.ToString();
        }
        else
        {
            var properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            List<string> source = [];
            foreach (string field in classAttribute.Fields)
            {
                var property = properties.FirstOrDefault(p => p.Name.Equals(field, StringComparison.OrdinalIgnoreCase));
                if (property != null)
                {
                    var value = property.GetValue(this, null)?.ToString();
                    if (string.IsNullOrEmpty(value) == false)
                    {
                        source.Add(value);
                    }
                }
            }

            var result = string.Join(classAttribute.Join, source)?.Trim();

            return result;
        }
    }
}
