using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.Core.Repositories;

public interface IBookRepository
{
    ICollection<Book> GetBooks();
    Book? GetBookById(string uniqueIdentifier);
    ICollection<Book> GetBooksByAuthor(string author);
    Book? GetBookByTitle(string title);
    Task<Book> CreateBookAsync(Book book);
    Task<Book> DeleteBookAsync(string uniqueIdentifier);
    Task<Book> UpdateBookAsync(Book book);
}