using StaffManagement.Core.BusinessObjects.DataManagements;
using StaffManagement.Domain.Interfaces.Infras;
using StaffManagement.Infrastructure.Repositories;
using StaffManagement.Infrastructure.Services;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Repositories;

public interface IEmployeeRepository : ISXRepository<Employee> { }

public class EmployeeRepository : SXRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ISXApplicationDbService dbService) : base(dbService)
    {
    }
}
