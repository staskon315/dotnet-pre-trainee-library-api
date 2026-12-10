interface IAuthorService
{
    List<Author> GetallAuthors();
    Author? GetAuthorByID(int id);
    Author? CreateAuthor(CreateAuthorRequest authorRequest);
    bool UpdateAuthor( UpdateAuthorRequest updateAuthor, int id);
    string DeleteAuthor(int id);
    bool IsExist(int id);
}