using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class SearchBooksByAuthor : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public SearchBooksByAuthor(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => Titles.SearchBookByAuthorTitle;

    public async Task ExecuteAsync()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookAuthorToSearchMessage, true);
        
        var author = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(author))
        {
            ConsoleOutput.DisplayRedMessage(Messages.InputErrorMessage);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToTryAgainMessage, indentLine: true);
            Console.ReadKey();
            
            ConsoleOutput.DisplayMessage(Messages.EnterBookAuthorToSearchMessage, true);
            author = Console.ReadLine();
        }
        
        var foundBooks = _libraryService.SearchBooksByAuthor(author);
        ConsoleOutput.DisplayBooks(foundBooks);

        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}