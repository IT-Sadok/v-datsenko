namespace ConsoleLibrary.Commands;

public class CloseAppCommand : IMenuCommand
{
    public string Message => "Close an application";

    public void Execute()
    {
        Environment.Exit(0);
    }
}