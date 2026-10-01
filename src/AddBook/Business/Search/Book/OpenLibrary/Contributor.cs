namespace AddBook.Business.Search.Book.OpenLibrary
{
    public readonly record struct Contributor
    {
        public string Role { get; init; }
        public string Name { get; init; }
    }
}
