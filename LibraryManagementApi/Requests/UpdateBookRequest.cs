class UpdateBookRequest
{
    public string? Title { get; set; }
    public int PublishedYear { get; set; }
    public int AuthorId { get; set; }
    public UpdateBookRequest(string title, int publishedYear, int authorId)
    {
        Title = title;
        PublishedYear = publishedYear;
        AuthorId = authorId;
    }

}