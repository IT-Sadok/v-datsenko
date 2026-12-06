namespace ConsoleLibrary.Core.Entities;

public class Book
{
    public string UniqueIdentifier { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public DateOnly PublishDate { get; set; }
    
    public BookStatus BookStatus { get; private set; }

    public bool TryBorrow()
    {
        if (BookStatus != BookStatus.Available) 
            return false;
        
        BookStatus = BookStatus.Borrowed;
        return true;
    }
    
    public bool TryReturn()
    {
        if (BookStatus != BookStatus.Borrowed) 
            return false;
        
        BookStatus = BookStatus.Available;
        return true;
    }

    public override string ToString() => $"{UniqueIdentifier} - \"{Title}\" - {Author} - {PublishDate} - {BookStatus}";
}