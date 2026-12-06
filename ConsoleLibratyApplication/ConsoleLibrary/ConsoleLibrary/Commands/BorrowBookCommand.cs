using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class BorrowBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public BorrowBookCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Borrow a book";

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueIdToBorrowMessage, true);
        
        var uniqueIdentifier = Console.ReadLine();
        var result = _libraryService.BorrowBook(uniqueIdentifier);
        
        if(result == false)
        {
            ConsoleOutput.DisplayRedMessage(Messages.BookDoesNotExistMessage, true);
        }
        else
        {
            ConsoleOutput.DisplayMessage(Messages.BookBorrowedMessage, true);
        }
        
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}