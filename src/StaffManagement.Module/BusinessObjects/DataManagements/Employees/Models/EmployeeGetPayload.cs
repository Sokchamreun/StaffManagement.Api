using StaffManagement.Domain;
using StaffManagement.Domain.ViewModels;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;

public class EmployeeGetPayload : SXGetPayload
{
    public string StaffId { get; set; }
    public Gender? Gender { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
