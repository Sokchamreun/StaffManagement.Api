namespace StaffManagement.Domain.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
public class SXDisplayPropertyAttribute : Attribute
{
    readonly string[] fields;
    readonly string join;

    public SXDisplayPropertyAttribute(string join = ", ", params string[] fields)
    {
        this.join = join;
        this.fields = fields;
    }

    public string Join => join;
    public string[] Fields => fields;

}
