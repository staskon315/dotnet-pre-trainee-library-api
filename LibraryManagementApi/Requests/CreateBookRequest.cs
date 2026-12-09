class CreateBookRequest
{
    public string? Title {get ; private set;}
    public int PublishedYear {get ; private set;}
    public int AuthorId {get ; private set;}
    public CreateBookRequest(string title,int publishedYear, int authorId )
    {
        Title=title;
        PublishedYear=publishedYear;
        AuthorId=authorId;
    }

}