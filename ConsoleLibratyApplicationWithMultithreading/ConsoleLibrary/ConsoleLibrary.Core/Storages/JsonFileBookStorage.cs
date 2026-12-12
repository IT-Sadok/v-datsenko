using System.Text.Json;
using ConsoleLibrary.Core.Entities;
using ConsoleLibrary.Core.Logger;

namespace ConsoleLibrary.Core.Storages;

public class JsonFileBookStorage : IBookStorage
{
    private const string FilePath = @"data\books.json";
    
    private readonly ILogger _logger;
    
    public JsonFileBookStorage(ILogger logger)
    {
        _logger = logger;
    }
    
    public Dictionary<string, Book> LoadBooksFromFile()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

        if (!File.Exists(FilePath))
            return [];

        try
        {
            using FileStream openStream = File.OpenRead(FilePath);
            var booksFromFile = JsonSerializer.Deserialize<Dictionary<string, Book>>(openStream);
            
            return booksFromFile ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            File.Delete(FilePath);
            return [];
        }
    }

    public async Task SaveBooksToFileAsync(Dictionary<string, Book> books)
    {
        using FileStream createStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(createStream, books);
    }
}