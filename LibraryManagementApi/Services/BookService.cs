public class BookService : IBookService
{
    private readonly LibraryStore Store;
    public BookService(LibraryStore store)
    {
        Store = store;
    }

    public List<Book> GetallBooks(BookFilter filter)
    {
        IEnumerable<Book> response = Store.Books;
        if (filter.AuthorId is not null)
            response = response.Where(b => b.AuthorId == filter.AuthorId.Value);
        if (filter.Year is not null)
            response = response.Where(b => b.PublishedYear == filter.Year.Value);
        if (filter.Search is not null)
            response = response.Where(b => b.Title!.Contains(filter.Search.Trim(), StringComparison.OrdinalIgnoreCase));
        return response.ToList();
    }

    public Book? GetBookByID(int id) => Store.Books.FirstOrDefault(b => b.Id == id);

    public Book? CreateBook(CreateBookRequest bookRequest)
    {
        if (!IsExistForAuthor(bookRequest.AuthorId)) return null;
        if (string.IsNullOrWhiteSpace(bookRequest.Title)) return null;

        var newBook = new Book(Store.NextBookrId(),
                                bookRequest.Title!,
                                bookRequest.PublishedYear,
                                bookRequest.AuthorId);
        return newBook;
    }
    public bool UpdateBook(UpdateBookRequest bookRequest, int id)
    {
        var book = Store.Books.FirstOrDefault(b => b.Id == id);
        if (book is null) return false;
        if (string.IsNullOrWhiteSpace(bookRequest.Title)) return false;
        book.Title = bookRequest.Title;
        book.PublishedYear = bookRequest.PublishedYear;
        if (!IsExistForAuthor(bookRequest.AuthorId)) return false;
        book.AuthorId = bookRequest.AuthorId;
        return true;
    }

    public bool DeleteBook(int id)
    {
        var book = Store.Books.FirstOrDefault(b => b.Id == id);
        if (book is null) return false;
        Store.Books.Remove(book);
        return true;
    }

    public bool IsExistForAuthor(int authorId)
    {
        var author = Store.Authors.FirstOrDefault(a => a.Id == authorId);
        if (author is null) return false;
        else return true;
    }


}