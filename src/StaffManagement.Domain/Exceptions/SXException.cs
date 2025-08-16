namespace StaffManagement.Domain.Exceptions;

public class SXException : Exception
{
    public int StatusCode = 400;

    public SXException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }

    public SXException(string message) : base(message)
    {
    }

    public SXException(int statusCode, string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public SXException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
