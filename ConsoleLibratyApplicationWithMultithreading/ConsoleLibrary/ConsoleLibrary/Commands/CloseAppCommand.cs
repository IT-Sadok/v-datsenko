using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class CloseAppCommand : IMenuCommand
{
    public string Message => Titles.CloseAppTitle;

    public async Task ExecuteAsync()
    {
        Environment.Exit(0);
    }
}