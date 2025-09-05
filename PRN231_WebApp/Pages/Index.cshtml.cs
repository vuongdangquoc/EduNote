using Microsoft.AspNetCore.Mvc.RazorPages;
using PRN231_WebApp.DTOs.Document;
using PRN231_WebApp.DTOs.FlashcardSet;
using System.Text.Json;

namespace PRN231_WebApp.Pages;

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;
    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public List<DocumentResponseDTO> Documents { get; set; } = new();
    public List<FlashcardSetPublicDto> Flashcards { get; set; } = new();
    public async Task OnGet()
    {
        using var client = new HttpClient();
        string documentApiUrl = $"{_configuration["ApiSettings:BaseUrl"]}/api/Documents?Type=1";
        var documentResponse = await client.GetAsync(documentApiUrl);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };
        if (documentResponse.IsSuccessStatusCode)
        {
            string data = await documentResponse.Content.ReadAsStringAsync();
            DocumentListResponse? list = JsonSerializer.Deserialize<DocumentListResponse>(data, options);
            if (list != null)
            {
                Documents = list.Items.Take(4).ToList();
            }
        }
        else
        {
            Console.WriteLine("ERROR STATUS " + documentResponse.StatusCode);
        }

        string flashcardApiUrl = $"{_configuration["Api:BaseUrl"]}/api/Flashcard/GetTopPublic";
        var flashcardResponse = await client.GetAsync(flashcardApiUrl);
        if (flashcardResponse.IsSuccessStatusCode)
        {
            string data = await flashcardResponse.Content.ReadAsStringAsync();
            List<FlashcardSetPublicDto> list = JsonSerializer.Deserialize<List<FlashcardSetPublicDto>>(data, options) ?? [];
            if (list != null)
            {
                Flashcards = list;
            }
        }
        else
        {
            Console.WriteLine("ERROR STATUS " + flashcardResponse.StatusCode);
        }
    }
}
