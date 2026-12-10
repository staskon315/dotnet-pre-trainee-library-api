interface IBookService
{
    List<Book> GetallBooks();
    Book? GetBookByID(int id);
    Book? CreateBook(CreateBookRequest bookRequest);
    bool UpdateBook( UpdateBookRequest bookRequest, int id);
    List<Book> FilterBooks(string parametr);
    bool DeleteBook(int id);
    bool IsExistForAuthor(int authorId);
}