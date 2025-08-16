using DevExpress.Xpo;
using StaffManagement.Domain.Constants;

namespace StaffManagement.Core.BusinessObjects.DataManagements;

[Persistent(TableNameConstant.EMPLOYEE)]
public class Employee : Person
{
    public Employee(Session session) : base(session)
    {
    }

    [Persistent(PropertyNameConstant.STAFF_ID), Size(8)]
    public string StaffId
    {
        get => GetPropertyValue<string>(nameof(StaffId));
        set => SetPropertyValue(nameof(StaffId), value);
    }
}
