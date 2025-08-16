using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Domain.Builders;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Utils;
public class EmployeeUtil
{
    public static bool IsDuplicate(IEmployeeRepository repository, EmployeeModel model)
    {
        var expression = new SXExpressionBuilder<Employee>().SetExpression(x =>
            x.Id != model.Id &&
            x.FullName == model.FullName &&
            x.Gender == model.Gender &&
            x.DateOfBirth == model.DateOfBirth
        ).Build();
        var results = repository.GetObjects(expression);
        return results.TotalItem > 0;
    }
}
