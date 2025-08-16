using DevExpress.Xpo.Metadata;

namespace StaffManagement.Core.Converters;

public class DateTimeOffsetConverter : ValueConverter
{
    public override object ConvertFromStorageType(object value)
    {
        return value;
    }

    public override object ConvertToStorageType(object value)
    {
        if (value is DateTimeOffset offset)
        {
            var dto = value is null ? default : offset;
            return dto.ToString();
        }
        else if(value is DateTimeOffset?)
        {
            return value is null ? string.Empty : ((DateTimeOffset)value).ToString();
        }
        else
            return value;
    }

    public override Type StorageType
    {
        get { return typeof(string); }
    }
}
