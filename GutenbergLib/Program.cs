using Newtonsoft.Json;
using RestSharp;
using System.Drawing;
using Console = Colorful.Console;

class GutenbergAuthor
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}

class GutenbergResult
{
    [JsonProperty("results")]
    public List<GutenbergBookInfo>? Results { get; set; }
}

class GutenbergBookInfo
{
    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("authors")]
    public List<GutenbergAuthor>? Authors { get; set; }
}

class GutenbergApi
{
    private readonly RestClient client;

    public GutenbergApi(string baseUrl)
    {
        client = new RestClient(baseUrl);
        client.AddDefaultHeader("User-Agent", "MyGutenbergApp");
    }

    // Получение списка книг по имени автора  ( William Shakespeare )
    public async Task<List<GutenbergBookInfo>?> GetBooksByAuthorAsync(string author)
    {
        var request = new RestRequest($"?search={Uri.EscapeDataString(author)}", Method.Get);
        var response = await client.ExecuteAsync<GutenbergResult>(request);

        if (response.IsSuccessful)
            return response.Data?.Results;

        return null;
    }
}

class BookPrinter
{
    public static void PrintBooks(string author, List<GutenbergBookInfo> books)
    {
        Console.WriteLine($"\nКниги автора: {author}");
        Console.WriteLine(new string('-', 50));

        if (books.Count == 0)
        {
            Console.WriteLine("Не найдено ни одной книги!", Color.Red);
            return;
        }

        int count = 1;
        foreach (var book in books)
        {
            Console.WriteLine($"{count++}. {book.Title}");
        }
    }
}

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введите имя автора: ");
        string author = Console.ReadLine();

        var gutenbergApi = new GutenbergApi("https://gutendex.com/books/");
        var books = await gutenbergApi.GetBooksByAuthorAsync(author);

        if (books != null)
            BookPrinter.PrintBooks(author, books);
        else
            Console.WriteLine("Ошибка при получении данных!", Color.Red);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
