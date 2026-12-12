namespace ConsoleLibrary.Core.Constants;

public static class Constants
{
    public static class CommandTitles
    {
        public const string ShowAllBooksTitle = "Show all books";
        public const string AddBookTitle = "Add a new book"; 
        public const string BorrowBookTitle = "Borrow a book";
        public const string CloseAppTitle = "Close an application";
        public const string DeleteBookTitle = "Delete a book";
        public const string ReturnBookTitle = "Return a book";
        public const string SearchBookByTitleTitle = "Search a book by a title";
        public const string SearchBookByAuthorTitle = "Search a book by a author";
        public const string SimulateConcurrentUpdatingBookTitleTitle = "Simulate concurrent updating book title";
    }
    
    public static class UserMessages
    {
        public const string PressAnyKeyToTryAgainMessage = "Press any key to try again...";
        public const string PressAnyKeyToGoBackMessage = "Press any key to go back...";
        public const string EnterBookUniqueId = "Enter book unique id";
        public const string EnterBookTitleMessage = "Enter book title";
        public const string EnterBookAuthorMessage = "Enter book author";
        public const string EnterBookPublishDateMessage = "Enter book publish date";
        public const string BookSuccessfullyAddedMessage = "The book was successfully added with the following parameters:";
        public const string EnterBookUniqueIdToDeleteMessage = "Enter book unique id to delete";
        public const string BookDeletedMessage = "The book was successfully deleted with the following parameters:";
        public const string EnterBookTitleToSearchMessage = "Enter book title to search";
        public const string BookSuccessfullyWasFoundMessage = "The book was successfully found with the following parameters:";
        public const string EnterBookAuthorToSearchMessage = "Enter book author to search";
        public const string EnterBookUniqueIdToBorrowMessage = "Enter book unique id to borrow";
        public const string EnterBookUniqueIdToReturnMessage = "Enter book unique id to return";
        public const string BookBorrowedMessage = "Book borrowed!";
        public const string BookReturnedMessage = "Book returned!";
        public const string BookTitleWasSuccessfullyChangedMessage = "The book title was successfully changed!";
        
        //Error messages
        public const string InputErrorMessage = "Incorrect input!";
        public const string CommonErrorMessage = "An error occurred while performing the operation!";
        public const string BookWithIdentifierAlreadyExistsMessage = "Book with the identifier already exists!";
        public const string BookDoesNotExistMessage = "Book does not exist!";
        public const string BookNotAvailable =  "The Book isn't available!";
        public const string BookAlreadyAvailable =  "The book cannot be returned, as it has already been available!";
        public const string BookWithTitleNotFoundMessage = "Book with the given title does not exist!";
        
        private static Dictionary<string, string> _errorMessageByErrorCode = new()
        {
            [ErrorCodes.BookAlreadyExists] = BookWithIdentifierAlreadyExistsMessage,
            [ErrorCodes.BookDoesNotExist] = BookDoesNotExistMessage,
        };
        
        public static string GetMessageByErrorCodeOrDefault(string code) => _errorMessageByErrorCode.GetValueOrDefault(code, CommonErrorMessage);
    }
    
    public static class ErrorCodes
    {
        public const string BookAlreadyExists = "book_already_exists";
        public const string BookDoesNotExist = "book_does_not_exist";
    }
}