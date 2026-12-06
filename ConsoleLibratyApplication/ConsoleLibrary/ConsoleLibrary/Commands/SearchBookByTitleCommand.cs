using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class SearchBookByTitleCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public SearchBookByTitleCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Search a book by a title";

    public void Execute()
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
            ConsoleOutput.DisplayRedMessage(Messages.BookDoesNotExistMessage, true);
        }
        else
        {
            ConsoleOutput.DisplayMessage(foundBook.ToString());
        }

        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}