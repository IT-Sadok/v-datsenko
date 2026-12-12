using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Exceptions;
using ConsoleLibrary.Core.Logger;
using ConsoleLibrary.Core.Repositories;
using ErrorCodes = ConsoleLibrary.Core.Constants.Constants.ErrorCodes;

namespace ConsoleLibrary.Core.Services;

public class LibraryService
{
    private readonly SemaphoreSlim _semaphore = new(1, 1); 
    
    private readonly IBookRepository _bookRepository;
    private readonly ILogger _logger;
    
    public LibraryService(IBookRepository bookRepository, ILogger logger)
    {
        _bookRepository = bookRepository;
        _logger = logger;
    }

    public ICollection<Book> GetAllBooks() => CallWithThreadBlocking(() => _bookRepository.GetBooks());

    public Book? GetBookById(string uniqueIdentifier) => CallWithThreadBlocking(() => _bookRepository.GetBookById(uniqueIdentifier));
    
    public async Task<Book> AddBookAsync(Book book)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await _bookRepository.CreateBookAsync(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }
    
    public ICollection<Book> SearchBooksByAuthor(string author) => CallWithThreadBlocking(() => _bookRepository.GetBooksByAuthor(author));
    
    public Book? SearchBookByTitle(string title) => CallWithThreadBlocking(() => _bookRepository.GetBookByTitle(title));

    public async Task<Book> DeleteBookAsync(string uniqueIdentifier)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await _bookRepository.DeleteBookAsync(uniqueIdentifier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> BorrowBookAsync(string uniqueIdentifier)
    {
        await _semaphore.WaitAsync();
        try
        {
            var book = _bookRepository.GetBookById(uniqueIdentifier);
            if (book is null)
                throw new UserOperationException(ErrorCodes.BookDoesNotExist,
                    $"Book with identifier {uniqueIdentifier} doesn't exist");

            var result = book.TryBorrow();

            if (result)
                await UpdateBookWithoutThreadBlockingAsync(book);

            return result;
        }
        finally
        {
            _semaphore.Release();
        }
    }
    
    public async Task<bool> ReturnBook(string uniqueIdentifier)
    {
        await _semaphore.WaitAsync();
        try
        {
            var book = _bookRepository.GetBookById(uniqueIdentifier);
            if (book is null)
                throw new UserOperationException(ErrorCodes.BookDoesNotExist,
                    $"Book with identifier {uniqueIdentifier} doesn't exist");

            var result = book.TryReturn();

            if (result)
                await UpdateBookWithoutThreadBlockingAsync(book);

            return result;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Book> UpdateBookAsync(Book book)
    {
        await _semaphore.WaitAsync();
        try
        {
            await UpdateBookWithoutThreadBlockingAsync(book);
            return book;
        }
        finally
        {
            _semaphore.Release();
        }
    }
    
    public async Task ChangeTitle(string uniqueIdentifier, string newTitle)
    {
        await _semaphore.WaitAsync();
        try
        {
            var foundBook = _bookRepository.GetBookById(uniqueIdentifier);

            if (foundBook is null)
                throw new UserOperationException(ErrorCodes.BookDoesNotExist, $"Book with identifier {uniqueIdentifier} doesn't exist");

            foundBook.Title = newTitle;
            await UpdateBookWithoutThreadBlockingAsync(foundBook);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private T CallWithThreadBlocking<T>(Func<T> func)
    {
        _semaphore.Wait();
        try
        {
            return func();
        }
        finally
        {
            _semaphore.Release();
        }
    }
    
    private async Task<Book> UpdateBookWithoutThreadBlockingAsync(Book book)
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