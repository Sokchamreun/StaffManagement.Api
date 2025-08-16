using DevExpress.Xpo;
using StaffManagement.Domain;
using StaffManagement.Domain.Constants;

namespace StaffManagement.Core.BusinessObjects.DataManagements;

[Persistent(TableNameConstant.PERSON)]
public class Person : CoreBase
{
    public Person(Session session) : base(session)
    {
    }

    [Persistent(PropertyNameConstant.FULL_NAME), Size(SizeAttribute.Unlimited)]
    public string FullName
    {
        get => GetPropertyValue<string>(nameof(FullName));
        set => SetPropertyValue(nameof(FullName), value);
    }

    [Persistent(PropertyNameConstant.GENDER)]
    public Gender Gender
    {
        get => GetPropertyValue<Gender>(nameof(Gender));
        set => SetPropertyValue(nameof(Gender), value);
    }

    [Persistent(PropertyNameConstant.DOB)]
    public DateTime DateOfBirth
    {
        get => GetPropertyValue<DateTime>(nameof(DateOfBirth));
        set => SetPropertyValue(nameof(DateOfBirth), value);
    }
}
