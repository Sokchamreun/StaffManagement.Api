using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.DataResults;

public interface IEmployeeResult : ISXResult<Employee, EmployeeModel> { }
public class EmployeeResult : SXResult<Employee, EmployeeModel>, IEmployeeResult
{
    public EmployeeResult(Employee value) : base(value)
    {
    }

    public override EmployeeModel View(params object[] args)
    {
        return Value == null ? null : new EmployeeModel
        {
            Id = Value.Id,
            FullName = Value.FullName,
            Gender = Value.Gender,
            DateOfBirth = Value.DateOfBirth,
            StaffId = Value.StaffId
        };
    }
}

public interface IEmployeeResults : ISXResults<Employee, EmployeeModel> { }
public class EmployeeResults : SXResults<Employee, EmployeeModel>, IEmployeeResults
{
    public EmployeeResults(ISXGetObjectResult<Employee> result, int pageIndex, int pageSize)
        : base(result, pageIndex, pageSize)
    {
    }
    public override IReadOnlyCollection<EmployeeModel> View(params object[] args)
    {
        return Value?.Select(e => new EmployeeModel
        {
            Id = e.Id,
            StaffId = e.StaffId,
            FullName = e.FullName,
            Gender = e.Gender,
            DateOfBirth = e.DateOfBirth
        })?.ToList();
    }
}

public interface IEmployeeLookupResults : ISXResults<Employee, EmployeeModel> { }
public class EmployeeLookupResults : SXResults<Employee, EmployeeModel>, IEmployeeLookupResults
{
    public EmployeeLookupResults(ISXGetObjectResult<Employee> result) : base(result, 1, result.TotalItem)
    {
    }

    public override IReadOnlyCollection<EmployeeModel> View(params object[] args)
    {
        return Value?.Select(e => new EmployeeModel
        {
            Id = e.Id,
            StaffId = e.StaffId,
            FullName = e.FullName,
            Gender = e.Gender,
            DateOfBirth = e.DateOfBirth
        })?.ToList();
    }
}
