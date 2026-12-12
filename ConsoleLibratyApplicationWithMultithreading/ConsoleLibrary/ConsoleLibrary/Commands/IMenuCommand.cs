namespace ConsoleLibrary.Commands;

public interface IMenuCommand
{
    string Message { get; }
    Task ExecuteAsync();
}