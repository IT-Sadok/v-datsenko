namespace ConsoleLibrary.Core.Exceptions;

public class UserOperationException : Exception
{
    public string ErrorCode { get; private set; }

    public UserOperationException(string errorCode, string message) : base(message)
    {
        ErrorCode =  errorCode;
    }

    public UserOperationException(string errorCode, string message, Exception inner) : base(message, inner)
    {
        ErrorCode =  errorCode;
    }   
}