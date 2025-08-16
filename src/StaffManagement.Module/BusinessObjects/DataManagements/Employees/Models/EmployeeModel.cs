using StaffManagement.Domain;
using StaffManagement.Domain.Interfaces.Requests;
using StaffManagement.Domain.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Models;

public class EmployeeModel : SXDisplayViewModel, ISXPayload
{
    public Guid Id { get; set; }
    public string StaffId { get; set; }
    [Required]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Full name must be between 1 and 100 characters.")]
    public string FullName { get; set; }
    public Gender Gender { get; set; }

    [Required]
    [Range(typeof(DateTime), "1930-01-01", "2014-01-24", ErrorMessage = "Date of birth must be after 1930-01-01 and at least 10 years before today.")]
    public DateTime DateOfBirth { get; set; }
}