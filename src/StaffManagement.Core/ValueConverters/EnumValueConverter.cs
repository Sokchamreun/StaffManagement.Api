using DevExpress.Xpo.Metadata;

namespace StaffManagement.Core.ValueConverters;

public class EnumValueConverter<TEnum> : ValueConverter where TEnum : struct, Enum
{
    public override Type StorageType => typeof(string);

    public override object ConvertToStorageType(object value)
    {
        return value != null ? Enum.GetName(typeof(TEnum), value) : null;
    }

    public override object ConvertFromStorageType(object value)
    {
        return value != null ? Enum.Parse(typeof(TEnum), value.ToString(), true) : default(TEnum);
    }
}
