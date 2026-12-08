using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class DeleteBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;
    private readonly UserErrorMessagesService _errorMessagesService;

    public DeleteBookCommand(LibraryService libraryService, UserErrorMessagesService errorMessagesService)
    {
        _libraryService = libraryService;
        _errorMessagesService = errorMessagesService;
    }

    public string Message => Titles.DeleteBookTitle;

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueIdToDeleteMessage, true);
        
        var uniqueIdentifier = Console.ReadLine();

        Book deletedBook;
        try
        {
            deletedBook = _libraryService.DeleteBook(uniqueIdentifier);
        }
        catch (UserOperationException operationException)
        {
            ConsoleOutput.DisplayRedMessage(_errorMessagesService.GetMessageByErrorCodeOrDefault(operationException.ErrorCode), true);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
            Console.ReadKey();
            return;
        }
        
        ConsoleOutput.DisplayMessage(Messages.BookDeletedMessage, true);
        ConsoleOutput.DisplayBook(deletedBook, indentLine: true);
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}