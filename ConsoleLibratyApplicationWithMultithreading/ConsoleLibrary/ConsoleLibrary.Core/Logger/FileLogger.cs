namespace ConsoleLibrary.Core.Logger;

public class FileLogger : ILogger
{
    private const string FilePath = @"data\logs.txt";
    
    public void LogInformation(string message)
    {
        WriteToFile($"[Information] - {message}\n");
    }

    public void LogError(string message)
    {
        WriteToFile($"[Error] - {message}\n");
    }
    
    public void WriteToFile(string message)
    {
        File.AppendAllText(FilePath, message);
    }
}