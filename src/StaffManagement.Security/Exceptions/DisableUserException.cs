namespace StaffManagement.Security.Exceptions;

public class DisableUserException : Exception
{
    const string sms = "Disable user";
    public DisableUserException() : base(sms)
    {
    }
}
