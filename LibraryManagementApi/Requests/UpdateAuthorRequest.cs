class UpdateAuthorRequest
{
    public string? Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    UpdateAuthorRequest(string name, DateTime dateOfBirth)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
    }
}