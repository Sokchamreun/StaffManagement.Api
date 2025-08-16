using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.DataResults;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Services;

public interface IEmployeeService : ISXDataService<IEmployeeResult, EmployeeModel, IEmployeeResults, EmployeeGetPayload>
{
    //IEmployeeLookupResults GetLookup(EmployeeGetPayload payload);
}

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository repository;
    private readonly IEmployeeActionContainer actionContainer;

    public EmployeeService(IEmployeeActionContainer actionContainer, IEmployeeRepository repository)
    {
        this.actionContainer = actionContainer;
        this.repository = repository;
    }

    public async Task<IEmployeeResult> CreateAsync(EmployeeModel payload)
    {
        var action = actionContainer.CreateAction;
        var result = await action.ExecuteAsync(payload);
        return new EmployeeResult(result);
    }

    public async Task<IEmployeeResult> DeleteAsync(Guid id)
    {
        var action = actionContainer.Deleteaction;
        var result = await action.ExecuteAsync(id);
        return new EmployeeResult(result);
    }

    public IEmployeeResult FindById(Guid id)
    {
        var result = repository.FindObjectByKey(id);
        return new EmployeeResult(result);
    }

    public IEmployeeResults GetObjects(EmployeeGetPayload payload)
    {
        var action = actionContainer.GetAction;
        var result = action.Execute(payload);
        return new EmployeeResults(result, payload.PageIndex, payload.PageSize);
    }

    public async Task<IEmployeeResult> UpdateAsync(EmployeeModel payload)
    {
        var action = actionContainer.Updateaction;
        var result = await action.ExecuteAsync(payload);
        return new EmployeeResult(result);
    }
}
