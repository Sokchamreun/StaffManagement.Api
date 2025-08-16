namespace StaffManagement.Security.Exceptions;

public class IncorrectUsernamePasswordException : Exception
{
    const string sms = "Invalid username or password";
    public IncorrectUsernamePasswordException(string message) : base(message)
    {
    }

    public IncorrectUsernamePasswordException() : base(sms)
    {
    }
}
