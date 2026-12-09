class Book
{
    public int Id {get ; private set;}
    public string? Title {get ; private set;}
    public int PublishedYear {get ; private set;}
    public int AuthorId {get ; private set;}
    public Book(int id,string title,int publishedYear, int authorId )
    {
        Id=id;
        Title=title;
        PublishedYear=publishedYear;
        AuthorId=authorId;
    }

}