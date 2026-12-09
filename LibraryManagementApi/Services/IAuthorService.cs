interface IAuthorService
{
    List<Author> GetallAuthors();
    Author GetAuthorByID(int id);
    Author CreateAuthor(CreateAuthorRequest authorRequest);
    Author UpdateAuthor( UpdateAuthorRequest updateAuthor);
    bool DeleteAuthor(int id);
    bool IsExist(int id);
}