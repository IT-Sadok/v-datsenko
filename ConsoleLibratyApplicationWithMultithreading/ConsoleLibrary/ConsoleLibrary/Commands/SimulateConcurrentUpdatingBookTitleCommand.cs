using ConsoleLibrary.Core.Constants;
using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;
using Titles = ConsoleLibrary.Core.Constants.Constants.CommandTitles;
using Messages = ConsoleLibrary.Core.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Commands;

public class SimulateConcurrentUpdatingBookTitleCommand : IMenuCommand
{
    private readonly SemaphoreSlim _semaphore = new(1, 1); 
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
        
        ConsoleOutput.DisplayMessage(Messages.EnterBookTitleMessage, true);
        var newTitle = Console.ReadLine();
        
        try
        {
            Task[] tasks = new Task[100];
            for (var i = 0; i < 100; i++)
            {
                tasks[i] = ChangeTitle(uniqueIdentifier, newTitle, i);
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

    private async Task ChangeTitle(string uniqueIdentifier, string newTitle, int index)
    {
        await _semaphore.WaitAsync();
        try
        {
            var foundBook = _libraryService.GetBookById(uniqueIdentifier);

            if (foundBook is null)
                throw new UserOperationException(Constants.ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");

            foundBook.Title = $"{newTitle}{index}";
            await _libraryService.UpdateBookAsync(foundBook);
        }
        finally
        {
            _semaphore.Release();
        }
    } 
}