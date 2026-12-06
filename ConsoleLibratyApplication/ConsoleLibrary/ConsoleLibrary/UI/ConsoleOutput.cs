using ConsoleLibrary.Core.Entities;

namespace ConsoleLibrary.UI;

public static class ConsoleOutput
{
    public static void DisplayMessage(string message, bool clear = false)
    {
        if(clear)
            Console.Clear();
        
        Console.WriteLine(message);
    }
    
    public static void DisplayRedMessage(string message, bool clear = false)
    {
        if(clear)
            Console.Clear();
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
    
    public static void DisplayBookList(List<Book> books)
    {
        DisplayMessage("The number of books is: " + books.Count, true);
        foreach (var book in books)
        {
            DisplayMessage(book.ToString());
        }
    }
}