namespace ConsoleLibrary.Core.Logger;

public interface ILogger
{
    void LogInformation(string message);
    void LogError(string message);
}