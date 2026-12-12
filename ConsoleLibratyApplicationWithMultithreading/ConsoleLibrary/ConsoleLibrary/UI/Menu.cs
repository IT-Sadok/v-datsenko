using ConsoleLibrary.Commands;
using ConsoleLibrary.Core.Services;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;

namespace ConsoleLibrary.UI;

public class Menu
{
    private readonly Dictionary<int, IMenuCommand> _menuCommands;
    
    public Menu(LibraryService libraryService)
    {
        _menuCommands = new()
        {
            { 1, new ShowAllBooksCommand(libraryService) },
            { 2, new AddBookCommand(libraryService) },
            { 3, new DeleteBookCommand(libraryService) },
            { 4, new SearchBookByTitleCommand(libraryService) },
            { 5, new SearchBooksByAuthor(libraryService)},
            { 6, new BorrowBookCommand(libraryService) },
            { 7, new ReturnBookCommand(libraryService) },
            { 8, new SimulateConcurrentUpdatingBookTitleCommand(libraryService) },
            { 9, new CloseAppCommand()}
        };
    }
    
    public async Task RunAsync()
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

            await command.ExecuteAsync();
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