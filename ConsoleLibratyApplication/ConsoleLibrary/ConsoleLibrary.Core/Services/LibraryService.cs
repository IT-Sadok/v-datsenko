using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Logger;
using ConsoleLibrary.Core.Repositories;

namespace ConsoleLibrary.Core.Services;

public class LibraryService
{
    private readonly IBookRepository _bookRepository;
    private readonly ILogger _logger;
    
    public LibraryService(IBookRepository bookRepository, ILogger logger)
    {
        _bookRepository = bookRepository;
        _logger = logger;
    }

    public List<Book> GetAllBooks() => _bookRepository.GetBooks().ToList();

    public bool AddBook(Book book)
    {
        try
        {
            _bookRepository.CreateBook(book);
            return true;
        }
        catch (DuplicateItemException ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
    }

    public List<Book> SearchBooksByAuthor(string author) => _bookRepository.GetBooksByAuthor(author);

    public Book? SearchBookByTitle(string title) => _bookRepository.GetBookByTitle(title);
    
    public Book? DeleteBook(string uniqueIdentifier) => _bookRepository.DeleteBook(uniqueIdentifier);
    
    public bool BorrowBook(string uniqueIdentifier)
    {
        var book = _bookRepository.GetBook(uniqueIdentifier);
        if(book is null)
            return false;

        return book.TryBorrow();
    }
    
    public bool ReturnBook(string uniqueIdentifier)
    {
        var book = _bookRepository.GetBook(uniqueIdentifier);
        if(book is null)
            return false;

        return book.TryReturn();
    }
}