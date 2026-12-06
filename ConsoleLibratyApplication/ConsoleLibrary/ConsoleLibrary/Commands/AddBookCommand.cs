using System.Globalization;
using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class AddBookCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public AddBookCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => "Add a new book";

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
        Console.Clear();

        var result = _libraryService.AddBook(new Book()
        {
            UniqueIdentifier = uniqueIdentifier,
            Title = title,
            Author = author,
            PublishDate = publishDate
        });

        if (!result)
        {
            ConsoleOutput.DisplayRedMessage(Messages.BookWasntAddedMessage);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
            Console.ReadKey();
            return;
        }
            
        ConsoleOutput.DisplayMessage(Messages.BookSuccessfullyAddedMessage);
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage);
        Console.ReadKey();
    }
}