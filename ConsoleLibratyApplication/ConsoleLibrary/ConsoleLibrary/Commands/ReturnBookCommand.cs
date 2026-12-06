using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class ReturnBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public ReturnBookCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Return a book";

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueIdToReturnMessage, true);
        
        var uniqueIdentifier = Console.ReadLine();
        var result = _libraryService.ReturnBook(uniqueIdentifier);
        
        if(result == false)
        {
            ConsoleOutput.DisplayRedMessage(Messages.BookDoesNotExistMessage, true);
        }
        else
        {
            ConsoleOutput.DisplayMessage(Messages.BookReturnedMessage, true);
        }
        
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}