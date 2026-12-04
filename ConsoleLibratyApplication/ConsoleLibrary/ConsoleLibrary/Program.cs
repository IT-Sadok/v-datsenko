using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Logger;
using ConsoleLibrary.Core.Repositories;
using ConsoleLibrary.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleLibrary;

class Program
{
    static void Main(string[] args)
    {
        var title = "Harry Potter and the Philosopher's Stone";
        var author = "J.K. Rowling";
        
        var services = new ServiceCollection();
        RegisterDependencies(services);
        
        var serviceProvider = services.BuildServiceProvider();

        var libraryService = serviceProvider.GetRequiredService<LibraryService>();
        var logger = serviceProvider.GetRequiredService<ILogger>();
        
        ShowAllBooks(libraryService, logger);

        var id = Guid.NewGuid().ToString();
        
        libraryService.AddBook(new Book()
        {
            UniqueIdentifier = id,
            Title = "Harry Potter and the Philosopher's Stone",
            Author = "J.K. Rowling",
            PublishDate = DateOnly.FromDateTime(DateTime.Now)
        });
        
        libraryService.AddBook(new Book()
        {
            UniqueIdentifier = id,
            Title = "Harry Potter and the Philosopher's Stone",
            Author = "J.K. Rowling",
            PublishDate = DateOnly.FromDateTime(DateTime.Now)
        });
        
        ShowAllBooks(libraryService, logger);
        
        var foundbookByTitle = libraryService.SearchBookByTitle(title);
        logger.Log(foundbookByTitle.ToString());
        
        var foundbookByAuthor = libraryService.SearchBookByAuthor(author);
        logger.Log(foundbookByAuthor.ToString());

        libraryService.BorrowBook(foundbookByAuthor.UniqueIdentifier);
        
        ShowAllBooks(libraryService, logger);
        
        libraryService.ReturnBook(foundbookByAuthor.UniqueIdentifier);
        
        ShowAllBooks(libraryService, logger);
        
        libraryService.DeleteBook(foundbookByAuthor.UniqueIdentifier);
        
        ShowAllBooks(libraryService, logger);
    }

    static void ShowAllBooks(LibraryService libraryService, ILogger logger)
    {
        var books =  libraryService.GetAllBooks();
        logger.Log("The number of books is: " + books.Count);
        foreach (var book in books)
        {
            logger.Log(book.ToString());
        }
    }
    
    static void RegisterDependencies(ServiceCollection services)
    {
        services.AddSingleton<IBookRepository, InMemoryBookRepository>();
        services.AddSingleton<LibraryService>();
        services.AddSingleton<ILogger, ConsoleLogger>();
    }
}