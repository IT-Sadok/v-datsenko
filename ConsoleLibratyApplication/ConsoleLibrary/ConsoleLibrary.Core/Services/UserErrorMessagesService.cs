using ErrorCodes = ConsoleLibrary.Core.Constants.Constants.ErrorCodes;
using ErrorMessages = ConsoleLibrary.Core.Constants.Constants.UserMessages;

namespace ConsoleLibrary.Core.Services;

public class UserErrorMessagesService
{
    private readonly Dictionary<string, string> _errorMessageByErrorCode = new()
    {
        [ErrorCodes.BookAlreadyExists] = ErrorMessages.BookWithIdentifierAlreadyExistsMessage,
        [ErrorCodes.BookDoesNotExist] = ErrorMessages.BookDoesNotExistMessage,
    };

    public string GetMessageByErrorCodeOrDefault(string code) => _errorMessageByErrorCode.GetValueOrDefault(code, ErrorMessages.CommonErrorMessage);
}