public class LibraryStore
{
    public List<Book> Books { get; } = new();
    public List<Author> Authors { get; } = new();
    private int BooksId = 1;
    private int AuthorsId = 1;
    public int NextAuthorId()=>AuthorsId++;
    public int NextBookrId()=>BooksId++;
}