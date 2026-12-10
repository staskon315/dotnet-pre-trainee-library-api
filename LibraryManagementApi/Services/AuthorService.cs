public class AuthorService : IAuthorService
{
    private readonly LibraryStore Store;
    public AuthorService(LibraryStore store) => Store = store;

    public List<Author> GetallAuthors()
    {
        return Store.Authors;
    }

    public Author? GetAuthorByID(int id)
    {
        foreach (Author author in Store.Authors)
        {
            if (author.Id == id) return author;
        }
        return null;
    }


    public Author? CreateAuthor(CreateAuthorRequest authorRequest)
    {
        string? name = authorRequest.Name;
        if (string.IsNullOrWhiteSpace(name)) return null;
        var date = authorRequest.DateOfBirth;
        int id = Store.NextAuthorId();
        var author = new Author(id, name!, date);
        Store.Authors.Add(author);
        return author;
    }
    public bool UpdateAuthor(UpdateAuthorRequest updateAuthor, int id)
    {
        var newName = updateAuthor.Name;
        if (string.IsNullOrWhiteSpace(newName)) return false;
        var newDate = updateAuthor.DateOfBirth;
        foreach (Author author in Store.Authors)
        {
            if (author.Id == id)
            {
                author.DateOfBirth = newDate;
                author.Name = newName;
                return true;
            }
        }
        return false;
    }

    public string DeleteAuthor(int id)
    {
        var author = Store.Authors.FirstOrDefault(a => a.Id == id);
        if (author is null) return "NotFound";
        if (Store.Books.Any(b => b.AuthorId == id)) return "HasBooks";
        Store.Authors.Remove(author);
        return "Deleted";
    }


    public bool IsExist(int id) => Store.Authors.Any(a => a.Id == id);
}