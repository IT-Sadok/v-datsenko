namespace ConsoleLibrary.Core.Exceptions;

public class DuplicateItemException : Exception
{
    public DuplicateItemException(string message) : base(message) { }
    public DuplicateItemException(string message, Exception inner) : base(message, inner) { }   
}