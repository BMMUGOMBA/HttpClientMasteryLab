using System.Diagnostics;
using System.Net.Http;
using AsyncMasteryLab.Models;

using var client = new HttpClient
{
    BaseAddress = new Uri("https://jsonplaceholder.typicode.com/"),
    Timeout = TimeSpan.FromSeconds(30)
};

List<string> endpoints = new()
{
    "posts/1",
    "users/1",
    "comments/1",
    "albums/1",
    "todos/1"
};

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("     CONCURRENT API REQUEST EXECUTOR");
    Console.WriteLine("========================================");
    Console.WriteLine();
    Console.WriteLine("1. Execute sequential requests");
    Console.WriteLine("2. Execute concurrent requests");
    Console.WriteLine("3. Compare execution performance");
    Console.WriteLine("4. Display results as they complete");
    Console.WriteLine("0. Exit");
    Console.WriteLine();
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            DisplayResults(await ExecuteSequentiallyAsync(client, endpoints));
            break;

        case "2":
            DisplayResults(await ExecuteConcurrentlyAsync(client, endpoints));
            break;

        case "3":
            await ComparePerformanceAsync(client, endpoints);
            break;

        case "4":
            await ExecuteAsCompletedAsync(client, endpoints);
            break;

        case "0":
        case null: // input stream closed
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

static async Task<RequestResult> SendRequestAsync(
    HttpClient client,
    string endpoint)
{
    var stopwatch = Stopwatch.StartNew();

    try
    {
        using HttpResponseMessage response = await client.GetAsync(endpoint);

        byte[] bytes = await response.Content.ReadAsByteArrayAsync();
        string body = await response.Content.ReadAsStringAsync();

        stopwatch.Stop();

        // A 404 or 500 arrives here too: it is a response, not an exception.
        return new RequestResult
        {
            Endpoint = endpoint,
            StatusCode = (int)response.StatusCode,
            ReasonPhrase = response.ReasonPhrase,
            Body = body,
            SizeInBytes = bytes.Length,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
            IsSuccessful = response.IsSuccessStatusCode
        };
    }
    catch (HttpRequestException ex)
    {
        stopwatch.Stop();
        return CreateFailure(endpoint, ex.Message, stopwatch.ElapsedMilliseconds);
    }
    catch (TaskCanceledException)
    {
        // HttpClient reports its own timeout as a cancelled task.
        stopwatch.Stop();
        return CreateFailure(endpoint, "The request timed out.", stopwatch.ElapsedMilliseconds);
    }
}

static RequestResult CreateFailure(string endpoint, string message, long elapsed)
{
    return new RequestResult
    {
        Endpoint = endpoint,
        IsSuccessful = false,
        ErrorMessage = message,
        ElapsedMilliseconds = elapsed
    };
}

static async Task<List<RequestResult>> ExecuteSequentiallyAsync(
    HttpClient client,
    List<string> endpoints)
{
    var results = new List<RequestResult>();

    foreach (string endpoint in endpoints)
    {
        // The next request does not start until this one finishes.
        RequestResult result = await SendRequestAsync(client, endpoint);
        results.Add(result);
    }

    return results;
}

static async Task<RequestResult[]> ExecuteConcurrentlyAsync(
    HttpClient client,
    List<string> endpoints)
{
    var tasks = new List<Task<RequestResult>>();

    foreach (string endpoint in endpoints)
    {
        // Calling the method starts the request. No await yet.
        tasks.Add(SendRequestAsync(client, endpoint));
    }

    // Results come back in the order of the tasks, not the order they finished.
    return await Task.WhenAll(tasks);
}

static async Task ExecuteAsCompletedAsync(
    HttpClient client,
    List<string> endpoints)
{
    var tasks = new List<Task<RequestResult>>();

    foreach (string endpoint in endpoints)
    {
        tasks.Add(SendRequestAsync(client, endpoint));
    }

    while (tasks.Count > 0)
    {
        Task<RequestResult> finished = await Task.WhenAny(tasks);
        tasks.Remove(finished);

        DisplayResult(await finished);
    }
}

static void DisplayResults(IEnumerable<RequestResult> results)
{
    foreach (RequestResult result in results)
    {
        DisplayResult(result);
    }
}

static void DisplayResult(RequestResult result)
{
    string status = result.StatusCode is null
        ? "N/A"
        : $"{result.StatusCode} {result.ReasonPhrase}";

    Console.WriteLine($"Endpoint: {result.Endpoint}");
    Console.WriteLine($"Status: {status}");
    Console.WriteLine($"Time: {result.ElapsedMilliseconds} ms");
    Console.WriteLine($"Size: {result.SizeInBytes} bytes");
    Console.WriteLine($"Successful: {result.IsSuccessful}");

    if (result.ErrorMessage is not null)
    {
        Console.WriteLine($"Error: {result.ErrorMessage}");
    }

    Console.WriteLine();
}

static async Task ComparePerformanceAsync(
    HttpClient client,
    List<string> endpoints)
{
    const int rounds = 3;

    // Open the connections first, so neither strategy pays the setup cost.
    Console.WriteLine("Warming up...");
    await ExecuteConcurrentlyAsync(client, endpoints);

    double sequentialTotal = 0;
    double concurrentTotal = 0;
    int failures = 0;

    for (int round = 1; round <= rounds; round++)
    {
        var sequentialTimer = Stopwatch.StartNew();
        var sequentialResults = await ExecuteSequentiallyAsync(client, endpoints);
        sequentialTimer.Stop();

        var concurrentTimer = Stopwatch.StartNew();
        var concurrentResults = await ExecuteConcurrentlyAsync(client, endpoints);
        concurrentTimer.Stop();

        double sequential = sequentialTimer.Elapsed.TotalMilliseconds;
        double concurrent = concurrentTimer.Elapsed.TotalMilliseconds;

        sequentialTotal += sequential;
        concurrentTotal += concurrent;

        failures += sequentialResults.Count(r => !r.IsSuccessful);
        failures += concurrentResults.Count(r => !r.IsSuccessful);

        Console.WriteLine(
            $"Round {round}: sequential {sequential:F0} ms, concurrent {concurrent:F0} ms");
    }

    double sequentialTime = sequentialTotal / rounds;
    double concurrentTime = concurrentTotal / rounds;
    double timeSaved = sequentialTime - concurrentTime;

    Console.WriteLine();
    Console.WriteLine($"Average sequential: {sequentialTime:F0} ms");
    Console.WriteLine($"Average concurrent: {concurrentTime:F0} ms");
    Console.WriteLine($"Time saved:         {timeSaved:F0} ms");

    if (sequentialTime > 0)
    {
        Console.WriteLine($"Time reduction:     {timeSaved / sequentialTime * 100:F2}%");
    }

    if (concurrentTime > 0)
    {
        Console.WriteLine($"Speedup:            {sequentialTime / concurrentTime:F2}x");
    }

    if (failures > 0)
    {
        Console.WriteLine($"Warning: {failures} requests failed, so these timings may mislead.");
    }
}