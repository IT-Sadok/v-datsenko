using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class BorrowBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public BorrowBookCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => Titles.BorrowBookTitle;

    public async Task ExecuteAsync()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueIdToBorrowMessage, true);
        
        var uniqueIdentifier = Console.ReadLine();

        bool result;
        try{
            result = await _libraryService.BorrowBookAsync(uniqueIdentifier);
        }
        catch (UserOperationException operationException)
        {
            ConsoleOutput.DisplayRedMessage(Messages.GetMessageByErrorCodeOrDefault(operationException.ErrorCode), true);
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