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

    public Book? GetBookByAuthor(string author)
    {
        var books = GetBooks();
        return books.FirstOrDefault(b => b.Author == author);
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

    public Book? UpdateBook(Book book)
    {
        var foundBook = GetBook(book.UniqueIdentifier);
        if(foundBook is null)
            return  null;
        
        foundBook.Title = book.Title;
        foundBook.Author = book.Author;
        foundBook.PublishDate = book.PublishDate;
        
        return foundBook;
    }
}