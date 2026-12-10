using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.Core.Storages;

public interface IBookStorage
{
    Dictionary<string, Book> LoadBooksFromFile();
    void SaveBooksToFile(Dictionary<string, Book> books);
}