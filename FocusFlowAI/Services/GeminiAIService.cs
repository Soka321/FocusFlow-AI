
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FocusFlowAI.Models;

namespace FocusFlowAI.Services;

/**
1. Receives meeting notes.
2. Creates a prompt containing our extraction rules.
3. Serializes the request into JSON.
4. Sends an HTTP POST request to Gemini.
5. Reads Gemini's response.
6. Converts the returned JSON into our AIAnalysisResult C# object  */

public class GeminiAIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiAIService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
            ?? throw new InvalidOperationException(
                "GEMINI_API_KEY environment variable was not found.");
    }

    public async Task<AIAnalysisResult> AnalyzeNotesAsync(
        string notes,
        CancellationToken cancellationToken = default)
    {
        
var prompt = $$"""
    You are an AI meeting assistant.

    Analyse the following meeting notes.

    Return ONLY valid JSON in this exact structure:
    {
        "Summary": "A short meeting summary",
        "ActionItems": [
            {
                "Description": "Task description",
                "Owner": null,
                "DueDate": null,
                "Priority": "Not specified",
                "IsCompleted": false
            }
        ]
    }

    Rules:
    1. Only extract action items explicitly mentioned.
    2. Never invent owners or due dates.
    3. Use null when an owner or due date is not mentioned.
    4. Do not invent priorities. Use "Not specified" if absent.
    5. Do not mark tasks as completed unless explicitly stated.
    6. Return an empty ActionItems array if no tasks exist.

    MEETING NOTES:
    {{notes}}
    """;


        var requestBody = new
        {
            systemInstruction = new
            {
                parts = new[]
                {
                    new { text = "You analyse meeting notes and return structured JSON." }
                }
            },
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                temperature = 0.2
            }
        };

        var json = JsonSerializer.Serialize(requestBody);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");

        request.Headers.Add("x-goog-api-key", _apiKey);

        request.Content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        var responseContent = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Gemini API returned {(int)response.StatusCode}: {responseContent}");
        }

        using var document = JsonDocument.Parse(responseContent);

        var generatedText = document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(generatedText))
        {
            throw new InvalidOperationException(
                "Gemini returned an empty response.");
        }

        var result = JsonSerializer.Deserialize<AIAnalysisResult>(
            generatedText,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result ?? throw new InvalidOperationException(
            "Could not deserialize the Gemini response.");
    }
}
