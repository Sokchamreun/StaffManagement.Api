using StaffManagement.Domain.Interfaces.Infras;

namespace StaffManagement.Module.BusinessObjects.DataManagements.Employees.Actions;

public interface IEmployeeActionContainer : ISXActionContainer
{
    IEmployeeCreateAction CreateAction { get; }
    IEmployeeUpdateAction Updateaction { get; }
    IEmployeeGetAction GetAction { get; }
    IEmployeeDeleteAction Deleteaction { get; }
}

public class EmployeeActionContainer : IEmployeeActionContainer
{
    public EmployeeActionContainer(
        IEmployeeCreateAction createAction,
        IEmployeeUpdateAction updateAction,
        IEmployeeGetAction getAction,
        IEmployeeDeleteAction deleteAction)
    {
        CreateAction = createAction;
        Updateaction = updateAction;
        GetAction = getAction;
        Deleteaction = deleteAction;
    }

    public IEmployeeCreateAction CreateAction { get; private set; }
    public IEmployeeUpdateAction Updateaction { get; private set; }
    public IEmployeeGetAction GetAction { get; private set; }
    public IEmployeeDeleteAction Deleteaction { get; private set; }
}
