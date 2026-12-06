using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Exceptions;

namespace ConsoleLibrary.Core.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private readonly Dictionary<string, Book> _books = new();
    
    public IEnumerable<Book> GetBooks()
    {
        var books = _books.Values;
        return books;
    }

    public Book? GetBook(string uniqeIdentifier)
    {
        return _books.GetValueOrDefault(uniqeIdentifier);
    }

    public List<Book> GetBooksByAuthor(string author)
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
            throw new DuplicateItemException($"Book with identifier {book.UniqueIdentifier} already exists");
            
        return book;
    }

    public Book? DeleteBook(string uniqeIdentifier)
    {
        var book = GetBook(uniqeIdentifier);
        
        if(book is null)
            return null;
        
        _books.Remove(uniqeIdentifier);
        return book;
    }
}