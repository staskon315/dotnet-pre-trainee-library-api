using System.ComponentModel.DataAnnotations;

public class CreateBookRequest
{
    [Required]
    [MaxLength(200)]
    public string? Title { get; private set; }
    [Range(1000, 2027)]
    public int PublishedYear { get; private set; }
    [Range(1, int.MaxValue)]
    public int AuthorId { get; private set; }


}