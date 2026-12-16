using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AddBook.Business;
using AddBook.Business.Search.Book.OpenLibrary;

namespace AddBook.Business.Search.Book
{
    /// <summary>
    /// Open Library book search
    /// </summary>
    /// <remarks>
    /// https://openlibrary.org/developers/api
    /// </remarks>
    internal sealed class OpenLibraryBookSearch : IBookSearch
    {
        private static readonly Dictionary<string, string> ContributorRoleTranslation = new() { {"Translator", "Traducteur" }};
        private static readonly ConcurrentDictionary<string, Lazy<Task<Work>>> WorksCache = new();
        private static readonly ConcurrentDictionary<string, Lazy<Task<Author>>> AuthorsCache = new();
        private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerOptions.Web)
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient httpClient;

        public string Name => "Open Library";

        public OpenLibraryBookSearch(IHttpClientFactory httpClientFactory)
        {
            httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = new Uri("https://openlibrary.org/");

            // Identify your application with a User-Agent header and email
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("AddBook/1.0 (contact@laedit.net)"); // FIXME get mail from config?
        }

        public async Task<Result<Book>> Search(string isbn)
        {
            try
            {
                // get edition details
                var isbnResponse = await httpClient.GetAsync($"isbn/{isbn}.json");
                if (isbnResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return Result<Book>.Fail("Book not found.");
                }

                if (!isbnResponse.IsSuccessStatusCode)
                {
                    return Result<Book>.Fail($"Error during isbn request. {await isbnResponse.Content.ReadAsStringAsync()}");
                }

                var edition = await isbnResponse.Content.ReadFromJsonAsync<Edition>(JsonSerializerOptions);

                var book = new Book
                {
                    Isbn = isbn,
                    Title = GetTitle(edition),
                    Author = await GetAuthorAsync(edition),
                    Editor = string.Join(", ", edition.Publishers),
                    CoverUrl = $"https://covers.openlibrary.org/b/id/{edition.Covers[0]}-M.jpg",
                    Summary = edition.Description ?? (await GetWorkAsync(edition)).Description
                };

                return Result<Book>.Success(book);
            }
            catch (Exception ex)
            {
                return Result<Book>.Fail($"Exception during book search. {ex}");
            }
        }

        private async Task<string> GetAuthorAsync(Edition edition)
        {
            var author = "";
            if (edition.Authors is not null
                && edition.Authors.Count > 0)
            {
                author = string.Join(", ", await Task.WhenAll(edition.Authors.Select(async authorReference => (await GetAuthorAsync(authorReference.Key)).Name)));
            }
            else
            {
                var work = await GetWorkAsync(edition);
                author = string.Join(", ", await Task.WhenAll(work.Authors.Select(async authorReference => (await GetAuthorAsync(authorReference.Author.Key)).Name)));
            }

            if (edition.Contributors is not null
                && edition.Contributors.Count > 0)
            {
                author += $", {string.Join(", ", edition.Contributors.Select(contributor => $"{contributor.Name} ({TranslateContributorRole(contributor.Role)})"))}";
            }
            return author;
        }

        private static string TranslateContributorRole(string contributorRole)
        {
            if (ContributorRoleTranslation.TryGetValue(contributorRole, out var translatedRole))
            {
                return translatedRole;
            }
            return contributorRole;
        }

        private async Task<Work> GetWorkAsync(Edition edition)
        {
            return await WorksCache.GetOrAdd(edition.Works[0].Key,
                workKey => new Lazy<Task<Work>>(() => httpClient.GetFromJsonAsync<Work>($"{workKey}.json", JsonSerializerOptions))).Value;
        }

        private async Task<Author> GetAuthorAsync(string authorReference)
        {
            return await AuthorsCache.GetOrAdd(authorReference,
                authorKey => new Lazy<Task<Author>>(() => httpClient.GetFromJsonAsync<Author>($"{authorKey}.json", JsonSerializerOptions))).Value;
        }

        private static string GetTitle(Edition edition)
        {
            var title = new StringBuilder();
            if(edition.Series is  not null)
            {
                foreach(var serie in edition.Series)
                {
                    title.Append(serie);
                    title.Append(" - ");
                }
            }

            if (!string.IsNullOrEmpty(edition.FullTitle))
            {
                title.Append(edition.FullTitle);
                return title.ToString();
            }

            title.Append(edition.Title);

            if (string.IsNullOrEmpty(edition.Subtitle))
            {
                title.Append($" {edition.Subtitle}");
            }

            return title.ToString();
        }

    }
}
