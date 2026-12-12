using System.Text.Json;

namespace JsonMasteryLab;

public static class ResponseFormatter
{
    public static string PrettyJsonOrRaw(string content)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(content);

            return JsonSerializer.Serialize(document.RootElement, JsonSettings.Write);
        }
        catch (JsonException)
        {
            // Not JSON (HTML, XML, plain text, broken JSON): leave it alone.
            return content;
        }
    }
}