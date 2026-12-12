using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.Core.Storages;

public interface IBookStorage
{
    Dictionary<string, Book> LoadBooksFromFile();
    Task SaveBooksToFileAsync(Dictionary<string, Book> books);
}