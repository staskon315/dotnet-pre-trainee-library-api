using System.ComponentModel.DataAnnotations;

public class CreateBookRequest
{
    [Required]
    [MaxLength(200)]
    public string? Title { get; private set; }
    [Range(1000,2027)]
    public int PublishedYear { get; private set; }
    [Range(1,int.MaxValue)]
    public int AuthorId { get; private set; }
    public CreateBookRequest(string title, int publishedYear, int authorId)
    {
        Title = title;
        PublishedYear = publishedYear;
        AuthorId = authorId;
    }

}