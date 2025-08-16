namespace StaffManagement.Domain.Models;

public class SXSelectStatementResult
{
    public SXSelectStatementResult(SXSelectStatementResultRow[] rows)
    {
        Rows = rows;
    }

    public SXSelectStatementResultRow[] Rows;
}
