using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Domain.Builders;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;

public interface IEmployeeGetAction : ISXGetObjectAction<Employee, EmployeeGetPayload>
{
}

public class EmployeeGetAction : IEmployeeGetAction
{
    private readonly IEmployeeRepository repository;

    public EmployeeGetAction(IEmployeeRepository repository)
    {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public ISXGetObjectResult<Employee> Execute(EmployeeGetPayload payload, params object[] args)
    {
        if (payload == null)
        {
            throw new ArgumentNullException(nameof(payload), "Payload cannot be null");
        }

        if (payload.FromDate.HasValue && payload.ToDate.HasValue && payload.FromDate > payload.ToDate)
        {
            (payload.ToDate, payload.FromDate) = (payload.FromDate, payload.ToDate);
        }

        var expression = new SXExpressionBuilder<Employee>().SetExpression(x =>
            (string.IsNullOrEmpty(payload.StaffId) || x.StaffId.Contains(payload.StaffId)) &&
            (payload.Gender == null || x.Gender == payload.Gender.Value) &&
            (payload.FromDate == null || x.DateOfBirth.Date >= payload.FromDate.Value.Date) &&
            (payload.ToDate == null || x.DateOfBirth.Date <= payload.ToDate.Value.Date)
        ).Build();

        return repository.GetObjects(expression);
    }
}
