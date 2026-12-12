using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Services;
using ConsoleLibrary.UI;

namespace ConsoleLibrary;

public class LibraryApplication
{
    private readonly LibraryService _libraryService;
    private readonly Menu _menu;
    
    public LibraryApplication(LibraryService  libraryService, Menu menu)
    {
        _libraryService = libraryService;
        _menu = menu;

        InitializeBooks();
    }

    public Task RunAsync() => _menu.RunAsync();

    void InitializeBooks()
    {
        var books = _libraryService.GetAllBooks();
        
        if(books.Any())
            return;
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "Harry Potter and the Philosopher's Stone",
            Author = "J.K. Rowling",
            PublishDate = new DateOnly(1997, 6, 26)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "Harry Potter and the Chamber of Secrets",
            Author = "J.K. Rowling",
            PublishDate = new DateOnly(1998, 7, 2)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "Harry Potter and the Prisoner of Azkaban",
            Author = "J.K. Rowling",
            PublishDate = new DateOnly(1999, 7, 8)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "The Hobbit",
            Author = "J.R.R. Tolkien",
            PublishDate = new DateOnly(1937, 9, 21)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "The Fellowship of the Ring",
            Author = "J.R.R. Tolkien",
            PublishDate = new DateOnly(1954, 7, 29)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "1984",
            Author = "George Orwell",
            PublishDate = new DateOnly(1949, 6, 8)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "Animal Farm",
            Author = "George Orwell",
            PublishDate = new DateOnly(1945, 8, 17)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "The Great Gatsby",
            Author = "F. Scott Fitzgerald",
            PublishDate = new DateOnly(1925, 4, 10)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "The Hunger Games",
            Author = "Suzanne Collins",
            PublishDate = new DateOnly(2008, 9, 14)
        });
        
        _libraryService.AddBookAsync(new Book()
        {
            UniqueIdentifier = Guid.NewGuid().ToString(),
            Title = "The Da Vinci Code",
            Author = "Dan Brown",
            PublishDate = new DateOnly(2003, 3, 18)
        });
    }
}