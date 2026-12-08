using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class CloseAppCommand : IMenuCommand
{
    public string Message => Titles.CloseAppTitle;

    public void Execute()
    {
        Environment.Exit(0);
    }
}