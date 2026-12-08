using ConsoleLibrary.Commands;
using ConsoleLibrary.Core.Services;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;

namespace ConsoleLibrary.UI;

public class Menu
{
    private readonly Dictionary<int, IMenuCommand> _menuCommands;
    
    public Menu(LibraryService libraryService, UserErrorMessagesService userErrorMessagesService)
    {
        _menuCommands = new()
        {
            { 1, new ShowAllBooksCommand(libraryService) },
            { 2, new AddBookCommand(libraryService, userErrorMessagesService) },
            { 3, new DeleteBookCommand(libraryService,  userErrorMessagesService) },
            { 4, new SearchBookByTitleCommand(libraryService) },
            { 5, new SearchBooksByAuthor(libraryService)},
            { 6, new BorrowBookCommand(libraryService, userErrorMessagesService) },
            { 7, new ReturnBookCommand(libraryService, userErrorMessagesService) },
            { 8, new CloseAppCommand()}
        };
    }
    
    public void Run()
    {
        while (true)
        {
            ShowOptions();
            
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var number) || !_menuCommands.TryGetValue(number, out var command))
            {
                ConsoleOutput.DisplayRedMessage(Messages.InputErrorMessage, true);
                ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToTryAgainMessage, indentLine: true);
                Console.ReadKey();
                continue;
            }

            command.Execute();
        }
    }

    void ShowOptions()
    {
        Console.Clear();
        foreach (var command in _menuCommands)
        {
            Console.WriteLine($"{command.Key} - {command.Value.Message}");
        }
        Console.WriteLine();
    }
}