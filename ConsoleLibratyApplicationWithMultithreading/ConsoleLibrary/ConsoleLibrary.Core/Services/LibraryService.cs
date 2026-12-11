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

    public Book? GetBookById(string uniqueIdentifier) => _bookRepository.GetBookById(uniqueIdentifier);
    
    public async Task<Book> AddBookAsync(Book book)
    {
        try
        {
            return await _bookRepository.CreateBookAsync(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }

    public ICollection<Book> SearchBooksByAuthor(string author) => _bookRepository.GetBooksByAuthor(author);

    public Book? SearchBookByTitle(string title) => _bookRepository.GetBookByTitle(title);

    public async Task<Book> DeleteBookAsync(string uniqueIdentifier)
    {
        try
        {
            return await _bookRepository.DeleteBookAsync(uniqueIdentifier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }

    public async Task<bool> BorrowBookAsync(string uniqueIdentifier)
    {
        var book = _bookRepository.GetBookById(uniqueIdentifier);
        if(book is null)
            throw new UserOperationException(Constants.Constants.ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");
        
        var result = book.TryBorrow();

        if(result)
            await UpdateBookAsync(book);

        return result;
    }
    
    public async Task<bool> ReturnBook(string uniqueIdentifier)
    {
        var book = _bookRepository.GetBookById(uniqueIdentifier);
        if(book is null)
            throw new UserOperationException(Constants.Constants.ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");
        
        var result = book.TryReturn();
        
        if(result)
            await UpdateBookAsync(book);

        return result;
    }

    public async Task<Book> UpdateBookAsync(Book book)
    {
        try
        {
            await _bookRepository.UpdateBookAsync(book);
            return book;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }
}