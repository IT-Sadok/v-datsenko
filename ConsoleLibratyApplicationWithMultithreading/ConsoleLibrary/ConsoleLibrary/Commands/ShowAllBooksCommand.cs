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

    public async Task ExecuteAsync()
    {
        var books =  _libraryService.GetAllBooks();
        ConsoleOutput.DisplayBooks(books);
        ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
        Console.ReadKey();
    }
}