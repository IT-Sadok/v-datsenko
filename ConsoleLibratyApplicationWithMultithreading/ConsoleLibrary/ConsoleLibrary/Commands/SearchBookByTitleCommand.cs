using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class SearchBookByTitleCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public SearchBookByTitleCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => Titles.SearchBookByTitleTitle;

    public async Task ExecuteAsync()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookTitleToSearchMessage, true);
        
        var title = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(title))
        {
            ConsoleOutput.DisplayRedMessage(Messages.InputErrorMessage);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToTryAgainMessage);
            Console.ReadKey();
            
            ConsoleOutput.DisplayMessage(Messages.EnterBookTitleToSearchMessage, true);
            title = Console.ReadLine();
        }
        
        var foundBook = _libraryService.SearchBookByTitle(title);
        if (foundBook is null)
        {
            ConsoleOutput.DisplayRedMessage(Messages.BookWithTitleNotFoundMessage, true);
        }
        else
        {
            ConsoleOutput.DisplayMessage(Messages.BookSuccessfullyWasFoundMessage, true);
            ConsoleOutput.DisplayBook(foundBook, true);
        }

        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}