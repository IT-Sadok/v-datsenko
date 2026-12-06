using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class ShowAllBooksCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public ShowAllBooksCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Show all books";

    public void Execute()
    {
        var books =  _libraryService.GetAllBooks();
        ConsoleOutput.DisplayBookList(books);
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}