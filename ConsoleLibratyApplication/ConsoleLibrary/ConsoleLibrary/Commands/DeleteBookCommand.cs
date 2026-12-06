using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class DeleteBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public DeleteBookCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Delete a book";

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueIdToDeleteMessage, true);
        
        var uniqueIdentifier = Console.ReadLine();
        var deletedBook = _libraryService.DeleteBook(uniqueIdentifier);
        
        if(deletedBook is null)
        {
            ConsoleOutput.DisplayRedMessage(Messages.BookDoesNotExistMessage, true);
        }
        else
        {
            ConsoleOutput.DisplayMessage(Messages.BookDeletedMessage, true);
        }
        
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}