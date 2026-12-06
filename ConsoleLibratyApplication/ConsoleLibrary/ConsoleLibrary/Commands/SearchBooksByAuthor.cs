using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class SearchBooksByAuthor : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public SearchBooksByAuthor(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Search books by an author";

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookAuthorToSearchMessage, true);
        
        var author = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(author))
        {
            ConsoleOutput.DisplayRedMessage(Messages.InputErrorMessage);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToTryAgainMessage);
            Console.ReadKey();
            
            ConsoleOutput.DisplayMessage(Messages.EnterBookAuthorToSearchMessage, true);
            author = Console.ReadLine();
        }
        
        var foundBooks = _libraryService.SearchBooksByAuthor(author);
        ConsoleOutput.DisplayBookList(foundBooks);

        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}