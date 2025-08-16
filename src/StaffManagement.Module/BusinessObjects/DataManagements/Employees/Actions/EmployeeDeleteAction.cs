using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Domain.Exceptions;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;

public interface IEmployeeDeleteAction : ISXActionAsync<Employee, Guid>
{
}

public class EmployeeDeleteAction : IEmployeeDeleteAction
{
    private readonly IEmployeeRepository repository;

    public EmployeeDeleteAction(IEmployeeRepository repository)
    {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Employee Execute(Guid payload, params object[] args)
    {
        var entity = repository.FindObjectByKey(payload) ?? throw new SXException("Employee not found");
        repository.DeleteAsync(entity).GetAwaiter().GetResult();
        return entity;
    }

    public async Task<Employee> ExecuteAsync(Guid payload, params object[] args)
    {
        var entity = repository.FindObjectByKey(payload) ?? throw new SXException("Employee not found");
        await repository.DeleteAsync(entity);
        return entity;
    }
}
