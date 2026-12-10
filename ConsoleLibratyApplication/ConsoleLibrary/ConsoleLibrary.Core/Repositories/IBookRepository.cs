using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.Core.Repositories;

public interface IBookRepository
{
    ICollection<Book> GetBooks();
    Book? GetBookById(string uniqueIdentifier);
    ICollection<Book> GetBooksByAuthor(string author);
    Book? GetBookByTitle(string title);
    Book CreateBook(Book book);
    Book DeleteBook(string uniqueIdentifier);
    Book UpdateBook(Book book);
}