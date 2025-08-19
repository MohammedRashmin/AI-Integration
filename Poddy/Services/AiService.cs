using System.Text;
using System.Text.Json;

namespace Poddy.Services;

public interface IAiService
{
    Task<string> GenerateBusinessDescriptionAsync(string businessName, string category, string subcategory);
    Task<LoyaltySuggestions> GenerateLoyaltySuggestionsAsync(string category, string subcategory);
}

public class AiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _url;

    public AiService(IConfiguration configuration, HttpClient httpClient)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenRouter:ApiKey"] ?? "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";
        _url = configuration["OpenRouter:Url"] ?? "https://openrouter.ai/api/v1/chat/completions";
        
        // Set default headers
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        _httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "https://poddy-app.com");
        _httpClient.DefaultRequestHeaders.Add("X-Title", "Poddy");
    }

    public async Task<string> GenerateBusinessDescriptionAsync(string businessName, string category, string subcategory)
    {
        var prompt = $"Generate a compelling and professional business description for '{businessName}', a {category} business specializing in {subcategory}. " +
                    "The description should be engaging, highlight key benefits, and be approximately 2-3 sentences. " +
                    "Make it sound professional and appealing to potential customers.";

        var requestBody = new
        {
            model = "deepseek/deepseek-chat-v3-0324:free",
            messages = new[]
            {
                new { role = "system", content = "You are a professional business consultant helping to create compelling business descriptions." },
                new { role = "user", content = prompt }
            },
            max_tokens = 200,
            temperature = 0.7
        };

        try
        {
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(_url, content);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var responseData = JsonSerializer.Deserialize<OpenRouterResponse>(responseContent);
            
            return responseData?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "Unable to generate description at this time.";
        }
        catch (Exception ex)
        {
            // Log the exception in production
            return "Unable to generate description at this time. Please try again later.";
        }
    }

    public async Task<LoyaltySuggestions> GenerateLoyaltySuggestionsAsync(string category, string subcategory)
    {
        var prompt = $"Generate three loyalty program rewards for a {category} business specializing in {subcategory}. " +
                    "Provide: 1) A welcome gift for new customers, 2) A silver tier reward for regular customers, and 3) A gold tier reward for VIP customers. " +
                    "Make the rewards relevant and appealing to the business type. Keep each suggestion concise (1-2 sentences).";

        var requestBody = new
        {
            model = "deepseek/deepseek-chat-v3-0324:free",
            messages = new[]
            {
                new { role = "system", content = "You are a loyalty program specialist helping businesses create attractive customer rewards." },
                new { role = "user", content = prompt }
            },
            max_tokens = 300,
            temperature = 0.7
        };

        try
        {
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(_url, content);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync();
            var responseData = JsonSerializer.Deserialize<OpenRouterResponse>(responseContent);
            
            var aiResponse = responseData?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";

            // Parse the response to extract individual rewards
            var lines = aiResponse.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var welcomeGift = "";
            var silverReward = "";
            var goldReward = "";

            if (lines.Length >= 3)
            {
                welcomeGift = ExtractReward(lines[0]);
                silverReward = ExtractReward(lines[1]);
                goldReward = ExtractReward(lines[2]);
            }
            else
            {
                // Fallback if parsing fails
                welcomeGift = "Welcome discount on first purchase";
                silverReward = "Monthly special offers for regular customers";
                goldReward = "Exclusive VIP benefits and priority service";
            }

            return new LoyaltySuggestions(welcomeGift, silverReward, goldReward);
        }
        catch (Exception ex)
        {
            // Log the exception in production
            return new LoyaltySuggestions(
                "Welcome discount on first purchase",
                "Monthly special offers for regular customers",
                "Exclusive VIP benefits and priority service"
            );
        }
    }

    private static string ExtractReward(string line)
    {
        // Remove common prefixes like "1)", "2)", "3)" or "-"
        var cleaned = line.Trim();
        if (cleaned.StartsWith("1)") || cleaned.StartsWith("2)") || cleaned.StartsWith("3)") || cleaned.StartsWith("-"))
        {
            var index = cleaned.IndexOf(')');
            if (index > 0)
            {
                cleaned = cleaned.Substring(index + 1).Trim();
            }
        }
        return cleaned;
    }
}

public record LoyaltySuggestions(string WelcomeGift, string SilverReward, string GoldReward);

// OpenRouter API Response Models
public class OpenRouterResponse
{
    public Choice[]? Choices { get; set; }
}

public class Choice
{
    public Message? Message { get; set; }
}

public class Message
{
    public string? Content { get; set; }
}
