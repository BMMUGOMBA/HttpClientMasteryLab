using System.Text.Encodings.Web;
using System.Text.Json;

namespace JsonMasteryLab;

// Create the options once and reuse them everywhere.
public static class JsonSettings
{
    // Web defaults: camelCase names, case-insensitive matching.
    public static readonly JsonSerializerOptions Read = new(JsonSerializerDefaults.Web);

    public static readonly JsonSerializerOptions Write = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,

        // Keeps <, > and accented letters readable instead of \uXXXX.
        // Do not use this if the output will be embedded in an HTML page.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
}