interface IBookService
{
    List<Book> GetallBooks();
    Book GetBookByID(int id);
    Book CreateBook(CreateBookRequest bookRequest);
    Book UpdateBook( UpdateBookRequest bookRequest);
    List<Book> FilterBooks(string parametr);
    bool DeleteBook(int id);
    bool IsExistForAuthor(int authorId);
}