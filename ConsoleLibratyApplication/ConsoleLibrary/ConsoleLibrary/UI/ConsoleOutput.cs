using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.UI;

public static class ConsoleOutput
{
    public static void DisplayMessage(string message, bool clear = false, bool indentLine = false)
    {
        if(clear)
            Console.Clear();
        
        if(indentLine)
            Console.WriteLine();
        
        Console.WriteLine(message);
    }
    
    public static void DisplayRedMessage(string message, bool clear = false, bool indentLine = false)
    {
        if(clear)
            Console.Clear();
        
        if(indentLine)
            Console.WriteLine();
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
    
    public static void DisplayBooks(ICollection<Book> books)
    {
        DisplayMessage("The number of books is: " + books.Count, true);
        foreach (var book in books)
        {
            DisplayMessage(book.ToString());
        }
    }

    public static void DisplayBook(Book book, bool indentLine = false)
    {
        if(indentLine)
            Console.WriteLine();
        
        DisplayMessage($"Unique identifier - {book.UniqueIdentifier}");
        DisplayMessage($"Title - {book.Title}");
        DisplayMessage($"Author - {book.Author}");
        DisplayMessage($"Publish date - {book.PublishDate}");
    }
}