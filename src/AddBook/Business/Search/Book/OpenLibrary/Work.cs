using System.Collections.Generic;

namespace AddBook.Business.Search.Book.OpenLibrary
{
    public readonly record struct Work
    {
        public string Description { get; init; }

        public string Title { get; init; }

        public List<int> Covers { get; init; }

        public List<string> Subjects { get; init; }

        public string Key { get; init; }

        public List<AuthorReference> Authors { get; init; }

        public List<string> SubjectTimes { get; init; }

        public Reference Type { get; init; }

        public List<string> Genres { get; init; }

        public int LatestRevision { get; init; }

        public int Revision { get; init; }

        public string Subtitle { get; init; }
    }
}
