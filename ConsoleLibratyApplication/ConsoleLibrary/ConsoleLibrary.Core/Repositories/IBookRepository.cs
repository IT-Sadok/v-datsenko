using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.Core.Repositories;

public interface IBookRepository
{
    IEnumerable<Book> GetBooks();
    Book? GetBook(string uniqeIdentifier);
    Book? GetBookByAuthor(string author);
    Book? GetBookByTitle(string title);
    Book CreateBook(Book book);
    Book? DeleteBook(string uniqeIdentifier);
    Book? UpdateBook(Book book);
}