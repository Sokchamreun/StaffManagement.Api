namespace StaffManagement.Domain.Models;

public class SXSelectStatementResultRow
{
    public SXSelectStatementResultRow(object[] values)
    {
        Values = values;
    }

    public object[] Values;
}
