using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Core.Generators;
using StaffManagement.Domain.Exceptions;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Domain.Utils;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Utils;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;

public interface IEmployeeCreateAction : ISXActionAsync<Employee, EmployeeModel>
{
}

public class EmployeeCreateAction : IEmployeeCreateAction
{
    private readonly IEmployeeRepository repository;

    public EmployeeCreateAction(IEmployeeRepository repository)
    {
        this.repository = repository;
    }
    public async Task<Employee> ExecuteAsync(EmployeeModel payload, params object[] args)
    {
        if (payload == null)
        {
            throw new SXException("Null payload");
        }

        payload.FullName = SXStringUtil.NormalizeText(payload.FullName);
        if (EmployeeUtil.IsDuplicate(repository, payload))
        {
            throw new SXException("Employee already exist");
        }

        var entity = repository.CreateObject();
        entity.StaffId = SequenceGenerator.Generate<Employee>(entity, "EMP");
        entity.FullName = payload.FullName;
        entity.Gender = payload.Gender;
        entity.DateOfBirth = payload.DateOfBirth;

        await repository.CreateAsync(entity);

        return entity;
    }
}
