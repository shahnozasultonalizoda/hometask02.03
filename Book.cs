namespace W4;
public class Book
{
    public string Title {get; set;}
    public string Author {get; set;}
    public int PublicationYear {get; set;}
    public string Genre {get; set;}

    public Book(string title , string author , int publicationYear , string genre)
    {
        Title = title;
        Author = author;
        PublicationYear = publicationYear;
        Genre = genre;
    }
}