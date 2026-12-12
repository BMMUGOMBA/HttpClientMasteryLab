using System.Diagnostics;

//one Http client for the whole application. Reusing it reuses connection

using var client = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(30)
};

Console.WriteLine("HTTP Response Inspector");
Console.WriteLine("=======================");

do
{
    Console.WriteLine();
    Console.Write("GET URL:");
    string? url = Console.ReadLine()?.Trim();

    if(string.IsNullOrWhiteSpace(url))
    {
        Console.WriteLine("The URL cannot be empty");
        continue; //jumps to another request or question
    }
    
    if(!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) || 
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
    {
        Console.WriteLine("Enter a full URL starting with http:// or https://");
        continue;
    }

    await InspectResponseAsync(client, url);
}
while (AskYesNo("\nPerfom another request? (Y/N)"));
Console.WriteLine("Goodbye.");

static async Task InspectResponseAsync(HttpClient client, string url)
{
    try
    {
        var stopwatch = Stopwatch.StartNew();

        //get async downloads the shole body so the time includes it
        using HttpResponseMessage response = await client.GetAsync(url);

        stopwatch.Stop();
        byte[] bytes = await response.Content.ReadAsByteArrayAsync();
        string body = await response.Content.ReadAsStringAsync();

        DisplayMetadata(response, stopwatch.ElapsedMilliseconds, bytes.Length);
        DisplayHeaders(response);
        DisplayBody(body);

        if(AskYesNo("\nSave Response to  file? (Y/N): "))
        {
            string defaultName  = GetDefaultFileName(response);

            Console.Write($"File name [{defaultName}]: ");
            string ? input = Console.ReadLine()?.Trim();
            string fileName = string.IsNullOrWhiteSpace(input) ? defaultName : input;

            await SaveResponseAsync(bytes, fileName);
        }
    }

    catch(HttpRequestException ex)
    {
        //DNS Failure, refused connection TLS problem etc
        Console.WriteLine($"Request failed: {ex.Message}");
    }
    catch(TaskCanceledException)
    {
        Console.WriteLine("Request timed out");

    }
    catch(InvalidOperationException ex)
    {
        //for example the server declared a character set that .NET does not allow
        Console.WriteLine($"Could not process the response: {ex.Message}");
    }
}

static void DisplayMetadata(
    HttpResponseMessage response,
    long elapsedMilliseconds,
    int sizeBytes)
{
    var contentType = response.Content.Headers.ContentType;

    Console.WriteLine();
    Console.WriteLine($"Status:             {(int)response.StatusCode} {response.ReasonPhrase}");
    Console.WriteLine($"Time:               {elapsedMilliseconds} ms");
    Console.WriteLine($"Body size:          {sizeInBytes} B");
    Console.WriteLine($"HTTP Version:       {response.Version}");
    Console.WriteLine($"Media type:         {contentType?.MediaType ?? "(not specified)"}");
    Console.WriteLine($"Character encoding: {contentType?.CharSet ?? "(not specified)"}");
    Console.WriteLine($"Successful:         {response.IsSuccessStatusCode}");
}


static void DisplayHeaders(HttpResponseMessage response)
{
    Console.WriteLine("\nResponse headers");
    Console.WriteLine("----------------");

    foreach (var header in response.Headers)
    {
        Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
    }

    Console.WriteLine("\nContent headers");
    Console.WriteLine("---------------");

    foreach (var header in response.Content.Headers)
    {
        Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
    }
}

static void DisplayBody(string body)
{
    Console.WriteLine("\nResponse body");
    Console.WriteLine("-------------");
    Console.WriteLine(body.Length == 0 ? "(empty)" : body);
}

static string GetDefaultFileName(HttpResponseMessage response)
{
    string extension = response.Content.Headers.ContentType?.MediaType switch
    {
        "application/json" => ".json",
        "application/xml" or "text/xml" => ".xml",
        "text/html" => ".html",
        _ => ".txt"
    };

    return "response" + extension;
}

static async Task SaveResponseAsync(byte[] content, string fileName)
{
    try
    {
        // Write the original bytes, not the decoded string.
        await File.WriteAllBytesAsync(fileName, content);
        Console.WriteLine($"Saved {content.Length} bytes to {Path.GetFullPath(fileName)}");
    }
    catch (Exception ex) when (ex is IOException
                                  or UnauthorizedAccessException
                                  or ArgumentException)
    {
        Console.WriteLine($"Could not save the file: {ex.Message}");
    }
}

static bool AskYesNo(string question)
{
    while (true)
    {
        Console.Write(question);
        string? answer = Console.ReadLine()?.Trim();

        // null means the input stream closed, so stop asking.
        if (answer is null || answer.Equals("N", StringComparison.OrdinalIgnoreCase))
            return false;

        if (answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
            return true;

        Console.WriteLine("Please type Y or N.");
    }
}
