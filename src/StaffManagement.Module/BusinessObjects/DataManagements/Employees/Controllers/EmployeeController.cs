using Microsoft.AspNetCore.Mvc;
using StaffManagement.Infrastructure.Services;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;
using StaffManagement.Module.BusinessObjects.DataManagements.Employees.Services;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Controllers;

[Route("api/employee")]
public class EmployeeController : ControllerBase
{ 
    private readonly IEmployeeService service;
    private readonly ISXApplicationDbService dbService;

    public EmployeeController(IEmployeeService service, ISXApplicationDbService dbService)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));
        this.dbService = dbService ?? throw new ArgumentNullException(nameof(dbService));
    }

    [HttpGet]
    public IActionResult Gets([FromQuery] EmployeeGetPayload payload)
    {
        var results = service.GetObjects(payload);
        return Ok(results.View());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmployeeModel payload)
    {
        var results = await service.CreateAsync(payload);
        dbService.CommitChange();
        return Ok(results.View());
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] EmployeeModel payload)
    {
        var results = await service.UpdateAsync(payload);
        dbService.CommitChange();
        return Ok(results.View());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await service.DeleteAsync(id);
        dbService.CommitChange();
        return Ok(result.View());
    }
}
