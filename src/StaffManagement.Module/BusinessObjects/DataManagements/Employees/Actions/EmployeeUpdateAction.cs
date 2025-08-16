using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Domain.Exceptions;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Utils;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Utils;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;

public interface IEmployeeUpdateAction : ISXActionAsync<Employee, EmployeeModel>
{
}

public class EmployeeUpdateAction : IEmployeeUpdateAction
{
    private readonly IEmployeeRepository repository;

    public EmployeeUpdateAction(IEmployeeRepository repository)
    {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<Employee> ExecuteAsync(EmployeeModel payload, params object[] args)
    {
        if (payload == null)
        {
            throw new SXException("Null payload");
        }

        payload.FullName = SXStringUtil.NormalizeText(payload.FullName);

        var entity = repository.FindObjectByKey(payload.Id) ?? throw new SXException("Employee not found");
        entity.FullName = payload.FullName;
        entity.Gender = payload.Gender;
        entity.DateOfBirth = payload.DateOfBirth;

        if (EmployeeUtil.IsDuplicate(repository, payload))
        {
            throw new SXException("Employee already exist");
        }

        await repository.UpdateAsync(entity);

        return entity;
    }
}
