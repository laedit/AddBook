using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AddBook.Business.Search.Book.OpenLibrary
{
    /// <summary>
    /// Edition of a book in Open Library
    /// </summary>
    public readonly record struct Edition
    {
        public List<string> Publishers { get; init; }

        public string Subtitle { get; init; }

        public string Title { get; init; }

        public List<int> Covers { get; init; }

        public string FullTitle { get; init; }

        public string PublishDate { get; init; }

        public string Key { get; init; }

        public List<Reference> Authors { get; init; }

        public List<Reference> Works { get; init; }

        public List<string> LocalId { get; init; }

        public List<string> Isbn10 { get; init; }

        public List<string> Isbn13 { get; init; }

        public List<string> Series { get; init; }

        public int LatestRevision { get; init; }

        public int Revision { get; init; }

        public string Description { get; init; }

        public int NumberOfPages { get; init; }

        public List<Contributor> Contributors { get; init; }
    }
}
