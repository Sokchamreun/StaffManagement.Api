namespace StaffManagement.Security.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class EnumConverterAttribute : Attribute
{
    public Type ConverterType { get; }

    public EnumConverterAttribute(Type converterType)
    {
        ConverterType = converterType;
    }
}
