namespace StaffManagement.Security.Exceptions;

public class LockedoutException : Exception
{
    const string sms = "User account is locked.";
    public LockedoutException(string message) : base(message)
    {

    }
    public LockedoutException() : base(sms)
    {
    }
}
