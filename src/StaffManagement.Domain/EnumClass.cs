namespace StaffManagement.Domain;

public enum UserType
{
    User,
    Admin,
    SuperAdmin
}

public enum RecordStatus
{
    Active,
    Delete
}

public enum Privacy
{
    Private,
    Public,
    Custom
}

public enum Gender
{
    Male = 1,
    Female = 2,
}