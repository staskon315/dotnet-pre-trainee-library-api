using System.ComponentModel.DataAnnotations;

public class UpdateAuthorRequest
{
    [Required]
    [MaxLength(200)]
    public string? Name { get; set; }
    [Range(typeof(DateTime), "0001-01-01", "2027-12-31")]
    public DateTime DateOfBirth { get; set; }
    public UpdateAuthorRequest(string name, DateTime dateOfBirth)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
    }
}