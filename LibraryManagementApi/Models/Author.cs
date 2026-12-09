class Author
{
    public int Id {get ; private set;}
    public string? Name {get ; private set;}
    public DateTime DateOfBirth {get ; private set;}
    public Author(int id,string name,DateTime dateOfBirth)
    {
        Id=id;
        Name=name;
        DateOfBirth=dateOfBirth;
    }

}