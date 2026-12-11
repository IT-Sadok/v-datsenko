namespace ConsoleLibrary.Commands;

public interface IMenuCommand
{
    string Message { get; }
    void Execute();
}