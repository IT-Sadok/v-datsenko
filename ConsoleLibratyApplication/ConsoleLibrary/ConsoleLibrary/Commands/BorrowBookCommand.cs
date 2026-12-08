using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class BorrowBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;
    private readonly UserErrorMessagesService _errorMessagesService;

    public BorrowBookCommand(LibraryService libraryService, UserErrorMessagesService errorMessagesService)
    {
        _libraryService = libraryService;
        _errorMessagesService = errorMessagesService;
    }

    public string Message => Titles.BorrowBookTitle;

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueIdToBorrowMessage, true);
        
        var uniqueIdentifier = Console.ReadLine();

        bool result;
        try{
            result = _libraryService.BorrowBook(uniqueIdentifier);
        }
        catch (UserOperationException operationException)
        {
            ConsoleOutput.DisplayRedMessage(_errorMessagesService.GetMessageByErrorCodeOrDefault(operationException.ErrorCode), true);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
            Console.ReadKey();
            return;
        }

        if(!result)
        {
            ConsoleOutput.DisplayRedMessage(Messages.BookNotAvailable, true);
        }
        else
        {
            ConsoleOutput.DisplayMessage(Messages.BookBorrowedMessage, true);
        }
        
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}