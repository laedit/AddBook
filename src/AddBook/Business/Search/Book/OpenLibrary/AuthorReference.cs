namespace AddBook.Business.Search.Book.OpenLibrary
{
    public readonly record struct AuthorReference
    {
        public Reference Author { get; init; }

        public Reference Type { get; init; }
    }
}
