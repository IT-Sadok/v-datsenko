using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class SimulateConcurrentUpdatingBookTitleCommand : IMenuCommand
{
    private readonly LibraryService _libraryService;

    public SimulateConcurrentUpdatingBookTitleCommand(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }
    
    public string Message => Titles.SimulateConcurrentUpdatingBookTitleTitle;

    public async Task ExecuteAsync()
    {
        ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueId, true);
        var uniqueIdentifier = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(uniqueIdentifier))
        {
            ConsoleOutput.DisplayRedMessage(Messages.InputErrorMessage);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToTryAgainMessage);
            Console.ReadKey();
            
            ConsoleOutput.DisplayMessage(Messages.EnterBookUniqueId, true);
            uniqueIdentifier = Console.ReadLine();
        }
        
        ConsoleOutput.DisplayMessage(Messages.EnterBookTitleMessage, true);
        var newTitle = Console.ReadLine();
        
        try
        {
            Task[] tasks = new Task[100];
            for (var i = 0; i < 100; i++)
            {
                tasks[i] = _libraryService.ChangeTitle(uniqueIdentifier, $"{newTitle}{i}");
            }
            
            await Task.WhenAll(tasks);
            
            ConsoleOutput.DisplayMessage(Messages.BookTitleWasSuccessfullyChangedMessage, true);
            Console.ReadKey();
        }
        catch (UserOperationException operationException)
        {
            ConsoleOutput.DisplayRedMessage(Messages.GetMessageByErrorCodeOrDefault(operationException.ErrorCode), true);
            ConsoleOutput.DisplayMessage(Messages.PressAnyKeyToGoBackMessage, indentLine: true);
            Console.ReadKey();
        }
    }
}