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

    public Book CreateBook(Book book)
    {
        if(!_books.TryAdd(book.UniqueIdentifier, book))
            throw new UserOperationException(ErrorCodes.BookAlreadyExists, $"Book with identifier {book.UniqueIdentifier} already exists");

        SaveState();
            
        return book;
    }

    public Book DeleteBook(string uniqueIdentifier)
    {
        var book = GetBookById(uniqueIdentifier);
        
        if(book is null)
            throw new UserOperationException(ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");
        
        _books.Remove(uniqueIdentifier);
        SaveState();
        
        return book;
    }

    public Book UpdateBook(Book book)
    {
        var storedBook = GetBookById(book.UniqueIdentifier);
        
        if(storedBook is null)
            throw new UserOperationException(ErrorCodes.BookDoesNotExist, $"Book with identifier {book.UniqueIdentifier} doesn't exist");

        if (ReferenceEquals(storedBook, book))
        {
            SaveState();
            
            return book;
        }

        storedBook.Author = book.Author;
        storedBook.Title = book.Title;
        storedBook.PublishDate = book.PublishDate;
        storedBook.BookStatus =  book.BookStatus;
        
        SaveState();
        
        return storedBook;
    }

    private void SaveState()
    {
        _bookStorage.SaveBooksToFile(_books);
    }
}