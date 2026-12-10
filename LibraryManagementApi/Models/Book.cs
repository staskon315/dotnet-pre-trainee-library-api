public class Book
{
    public int Id {get ; private set;}
    public string? Title {get ;  set;}
    public int PublishedYear {get ;  set;}
    public int AuthorId {get ;  set;}
    public Book(int id,string title,int publishedYear, int authorId )
    {
        Id=id;
        Title=title;
        PublishedYear=publishedYear;
        AuthorId=authorId;
    }

}