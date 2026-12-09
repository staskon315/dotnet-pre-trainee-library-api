class CreateAuthorRequest
{
    public string? Name { get; private set; }
    public DateTime DateOfBirth { get; private set; }
    public CreateAuthorRequest(string name, DateTime dateOfBirth)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
    }
}