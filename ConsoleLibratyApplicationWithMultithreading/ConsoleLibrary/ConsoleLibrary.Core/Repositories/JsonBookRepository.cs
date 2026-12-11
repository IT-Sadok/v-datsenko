using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Storages;
using ErrorCodes = ConsoleLibrary.Core.Constants.Constants.ErrorCodes;

namespace ConsoleLibrary.Core.Repositories;

public class JsonBookRepository : IBookRepository
{
    private readonly IBookStorage _bookStorage;
    private readonly Dictionary<string, Book> _books;

    public JsonBookRepository(IBookStorage bookStorage)
    {
        _bookStorage = bookStorage;
        _books = _bookStorage.LoadBooksFromFile();
    }

    public ICollection<Book> GetBooks()
    {
        var books = _books.Values;
        return books;
    }

    public Book? GetBookById(string uniqueIdentifier)
    {
        return _books.GetValueOrDefault(uniqueIdentifier);
    }

    public ICollection<Book> GetBooksByAuthor(string author)
    {
        var books = GetBooks();
        return books.Where(b => b.Author == author).ToList();
    }

    public Book? GetBookByTitle(string title)
    {
        var books = GetBooks();
        return books.FirstOrDefault(b => b.Title == title);
    }

    public async Task<Book> CreateBookAsync(Book book)
    {
        if(!_books.TryAdd(book.UniqueIdentifier, book))
            throw new UserOperationException(ErrorCodes.BookAlreadyExists, $"Book with identifier {book.UniqueIdentifier} already exists");

        await SaveStateAsync();
            
        return book;
    }

    public async Task<Book> DeleteBookAsync(string uniqueIdentifier)
    {
        var book = GetBookById(uniqueIdentifier);
        
        if(book is null)
            throw new UserOperationException(ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");
        
        _books.Remove(uniqueIdentifier);
        await SaveStateAsync();
        
        return book;
    }

    public async Task<Book> UpdateBookAsync(Book book)
    {
        if (!_books.ContainsKey(book.UniqueIdentifier))
            throw new UserOperationException(ErrorCodes.BookDoesNotExist, $"Book with identifier {book.UniqueIdentifier} doesn't exist");
        
        _books[book.UniqueIdentifier] = book;
        await SaveStateAsync();
        return book;

    }

    private Task SaveStateAsync() => _bookStorage.SaveBooksToFileAsync(_books);
}