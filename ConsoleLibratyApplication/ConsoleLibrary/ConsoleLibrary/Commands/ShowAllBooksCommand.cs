using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;

namespace ConsoleLibrary.Commands;

public class ShowAllBooksCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public ShowAllBooksCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public string Message => Titles.ShowAllBooksTitle;

    public void Execute()
    {
        var books =  _libraryService.GetAllBooks();
        ConsoleOutput.DisplayBookList(books);
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}