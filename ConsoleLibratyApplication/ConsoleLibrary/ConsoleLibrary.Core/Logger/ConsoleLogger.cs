namespace ConsoleLibrary.Core.Logger;

public class ConsoleLogger : ILogger
{
    public void LogInformation(string message)
    {
        Console.WriteLine($"[Information] - {message}");
    }

    public void LogError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[Error] - {message}");
        Console.ResetColor();
    }
}