using System.ComponentModel.DataAnnotations;

public class UpdateBookRequest
{
    [Required]
    [MaxLength(200)]
    public string? Title { get; set; }
    [Range(1000, 2027)]
    public int PublishedYear { get; set; }
    [Range(1, int.MaxValue)]
    public int AuthorId { get; set; }

}