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

    public ICollection<Book> GetAllBooks() => _bookRepository.GetBooks().ToList();

    public Book AddBook(Book book)
    {
        try
        {
            return _bookRepository.CreateBook(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }

    public ICollection<Book> SearchBooksByAuthor(string author) => _bookRepository.GetBooksByAuthor(author);

    public Book? SearchBookByTitle(string title) => _bookRepository.GetBookByTitle(title);

    public Book DeleteBook(string uniqueIdentifier)
    {
        try
        {
            return _bookRepository.DeleteBook(uniqueIdentifier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }

    public bool BorrowBook(string uniqueIdentifier)
    {
        var book = _bookRepository.GetBookById(uniqueIdentifier);
        if(book is null)
            throw new UserOperationException(Constants.Constants.ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");
        
        var result = book.TryBorrow();

        if(result)
            UpdateBook(book);

        return result;
    }
    
    public bool ReturnBook(string uniqueIdentifier)
    {
        var book = _bookRepository.GetBookById(uniqueIdentifier);
        if(book is null)
            throw new UserOperationException(Constants.Constants.ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");
        
        var result = book.TryReturn();
        
        if(result)
            UpdateBook(book);

        return result;
    }

    private void UpdateBook(Book book)
    {
        try
        {
            _bookRepository.UpdateBook(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }
}