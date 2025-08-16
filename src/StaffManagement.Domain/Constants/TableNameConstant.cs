namespace StaffManagement.Domain.Constants;

public class TableNameConstant
{
    private const string DATA = "td_";
    private const string REPO = "repo_";

    public const string TABLE_PREFIX= "slash_x_";

    public const string PERSON = DATA + "person";
    public const string EMPLOYEE = DATA + "employee";

    public const string OID_GENERATOR = REPO + "oid_generator";
}
