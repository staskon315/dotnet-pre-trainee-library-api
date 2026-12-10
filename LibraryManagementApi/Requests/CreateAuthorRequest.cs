using System.ComponentModel.DataAnnotations;

public class CreateAuthorRequest
{
    [Required]
    [MaxLength(200)]
    public string? Name { get; private set; }
    [Range(typeof(DateTime), "0001-01-01", "2027-12-31")]
    public DateTime DateOfBirth { get; private set; }
    public CreateAuthorRequest(string name, DateTime dateOfBirth)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
    }
}