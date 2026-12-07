using BlazorApp.Core.Model;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using BlazorApp.Core.Enums;

namespace BlazorApp.Service;

public class IntentService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public IntentService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["OpenAI:ApiKey"]!;
    }


    public async Task<List<Intent>> ParseAsync(
        string text,
        string operationMap)
    {
        var intentJson =
            await ExecuteAsync(
                PromptType.ParseIntent,
                text,
                operationMap);

        //intentJson =
        //    await ExecuteAsync(
        //        PromptType.ResolveRows,
        //        intentJson,
        //        operationMap);

        return DeserializeIntent(
            intentJson);
    }

    private async Task<string> ExecuteAsync(PromptType promptType, string input, string operationMap)
    {
        var prompt =
            IntentParser.BuildPrompt(input, operationMap, promptType);

        using var request =
            new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.openai.com/v1/chat/completions");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                _apiKey);

        var body = new
        {
            model = "gpt-4o",
            messages = new object[]
            {
            new
            {
                role = "user",
                content = prompt
            }
            },
            temperature = 0
        };

        request.Content =
            new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");

        var response =
            await _http.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var json =
            await response.Content.ReadAsStringAsync();

        using var doc =
            JsonDocument.Parse(json);

        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()
            ?? "";

        return NormalizeResponse(content);
    }

    private List<Intent> DeserializeIntent(
    string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            // AIがReasonなどに改行を混ぜてきても落ちないようにする
            json = json.Replace("\r\n", " ")
                       .Replace("\n", " ")
                       .Replace("\r", " ");

            return JsonSerializer.Deserialize<List<Intent>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })
                ?? [];
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Intent Parse Failed.\n{json}",
                ex);
        }
    }

    private static string NormalizeResponse(
    string response)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            return "";
        }

        return response
            .Replace("```json", "")
            .Replace("```", "")
            .Trim();
    }
}
