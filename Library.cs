
namespace W4;

public class Library
{
    public List<Book> books = new List<Book> ();
    
    public void AddBook(Book book)
    {
        books.Add(book);
    }

    public void RemoveBook(Book book)
    {
        books.Remove(book);
    }

    public List<Book> SearchBookByAuthor(string author)
    {
       return books.Where(b => b.Author == author).ToList();

    }

    public List<Book> SearchBookByYear(int year)
    {
        return books.Where(b => b.PublicationYear == year).ToList();
    }

    public List<Book> SearchBookByGenre(string genre)
    {
        return books.Where(b => b.Genre == genre).ToList();
    }

    public int GetBoolCount()
    {
        return books.Count();


    }
    
    
}