using System.Globalization;
using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class AddBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;
    private readonly UserErrorMessagesService _errorMessagesService;

    public AddBookCommand(LibraryService libraryService, UserErrorMessagesService errorMessagesService)
    {
        _libraryService = libraryService;
        _errorMessagesService = errorMessagesService;
    }

    public string Message => Titles.AddBookTitle;

    public void Execute()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueId, true);
        var uniqueIdentifier = Console.ReadLine();
        
        ConsoleOutput.DisplayMessage(Messages.EnterBookTitleMessage, true);
        var title = Console.ReadLine();
        
        ConsoleOutput.DisplayMessage(Messages.EnterBookAuthorMessage, true);
        var author = Console.ReadLine();
        
        ConsoleOutput.DisplayMessage(Messages.EnterBookPublishDateMessage, true);
        var publishDateString = Console.ReadLine();
        DateOnly publishDate;
        while(!DateOnly.TryParse(publishDateString, CultureInfo.InvariantCulture, out publishDate))
        {
            ConsoleOutput.DisplayRedMessage(Messages.InputErrorMessage);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToTryAgainMessage);
            Console.ReadKey();
            
            ConsoleOutput.DisplayMessage(Messages.EnterBookPublishDateMessage, true);
            publishDateString = Console.ReadLine();
        }

        Book addedBook;
        try
        {
            addedBook = _libraryService.AddBook(new Book()
            {
                UniqueIdentifier = uniqueIdentifier,
                Title = title,
                Author = author,
                PublishDate = publishDate
            });
        }
        catch (UserOperationException operationException)
        {
            ConsoleOutput.DisplayRedMessage(_errorMessagesService.GetMessageByErrorCodeOrDefault(operationException.ErrorCode), true);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
            Console.ReadKey();
            return;
        }
            
        ConsoleOutput.DisplayMessage(Messages.BookSuccessfullyAddedMessage, true);
        ConsoleOutput.DisplayBook(addedBook, indentLine: true);
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}