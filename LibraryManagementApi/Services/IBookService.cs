interface IBookService
{
    List<Book> GetallBooks(BookFilter filter);
    Book? GetBookByID(int id);
    Book? CreateBook(CreateBookRequest bookRequest);
    bool UpdateBook( UpdateBookRequest bookRequest, int id);
    bool DeleteBook(int id);
    bool IsExistForAuthor(int authorId);
}