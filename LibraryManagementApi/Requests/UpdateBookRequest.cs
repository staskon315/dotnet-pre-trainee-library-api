class UpdateBookRequest
{
    public string? Title { get; set; }
    public int PublishedYear { get; set; }
    public int AuthorId { get; set; }
    UpdateBookRequest(string title, int publishedYear, int authorId)
    {
        Title = title;
        PublishedYear = publishedYear;
        AuthorId = authorId;
    }

}