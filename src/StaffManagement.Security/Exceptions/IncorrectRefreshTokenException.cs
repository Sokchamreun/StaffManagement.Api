namespace StaffManagement.Security.Exceptions;

public class IncorrectRefreshTokenException : Exception
{
    const string sms = "The refresh token is no longer valid.";
    public IncorrectRefreshTokenException() : base(sms)
    {
    }
}
