

using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;

[ApiController]
[Route("api/[controller]")]
public class FurnitureController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private const string DeepAiApiKey = "28bfd4dc-3167-43a3-9b9b-006e3be8e6b4";

    public FurnitureController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FurnitureRequest request)
    {
        string aiImageUrl = null;

        if (request.UseAI)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Api-Key", DeepAiApiKey);

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("text", request.Description)
            });

            var response = await client.PostAsync("https://api.deepai.org/api/text2img", content);
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonDocument.Parse(json);
            aiImageUrl = result.RootElement.GetProperty("output_url").GetString();
        }

        return Ok(new { aiImageUrl });
    }
}


public class FurnitureRequest
{
    public string Type { get; set; }
    public string Description { get; set; }
    public bool UseAI { get; set; }
}
