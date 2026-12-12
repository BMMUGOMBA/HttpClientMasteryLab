using System.Net;
using System.Text.Json;
using JsonMasteryLab;
using JsonMasteryLab.Models;

using var client = new HttpClient
{
    BaseAddress = new Uri("https://jsonplaceholder.typicode.com/"),
    Timeout = TimeSpan.FromSeconds(30)
};

bool running = true;

while (running)
{
    DisplayMenu();

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    // One handler for every menu option.
    try
    {
        switch (choice)
        {
            case "1":
                DisplayPosts(await GetListAsync<Post>(client, "posts"));
                break;

            case "2":
                if (ReadId("Post ID") is int postId)
                {
                    Post? post = await GetDataAsync<Post>(client, $"posts/{postId}");

                    if (post is null) Console.WriteLine("No post received.");
                    else DisplayPosts(new[] { post });
                }
                break;

            case "3":
                foreach (User user in await GetListAsync<User>(client, "users"))
                {
                    Console.WriteLine($"{user.Id,3}. {Show(user.Name)} ({Show(user.Email)})");
                }
                break;

            case "4":
                if (ReadId("User ID") is int userId)
                {
                    User? user = await GetDataAsync<User>(client, $"users/{userId}");

                    if (user is null) Console.WriteLine("No user received.");
                    else DisplayUserProfile(user);
                }
                break;

            case "5":
                if (ReadId("User ID") is int authorId)
                {
                    DisplayPosts(await GetListAsync<Post>(client, $"posts?userId={authorId}"));
                }
                break;

            case "6":
                if (ReadId("Post ID") is int commentPostId)
                {
                    DisplayComments(
                        await GetListAsync<Comment>(client, $"comments?postId={commentPostId}"));
                }
                break;

            case "7":
                DisplayStatistics(await GetListAsync<Post>(client, "posts"));
                break;

            case "8":
                await ExportJsonAsync(await GetListAsync<Post>(client, "posts"), "posts.json");
                break;

            case "9":
                Console.Write("Endpoint or full URL: ");
                await InspectJsonAsync(client, Console.ReadLine()?.Trim() ?? "");
                break;

            case "10":
                TestFormatter();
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
    catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
    {
        Console.WriteLine("Not found (404). Check the ID or endpoint.");
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"HTTP request failed: {ex.Message}");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("The request timed out.");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"Could not read the JSON: {ex.Message}");
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        Console.WriteLine($"File error: {ex.Message}");
    }
}

static void DisplayMenu()
{
    Console.WriteLine("""

        =========================================
               API DATA PROCESSING EXPLORER
        =========================================

        1. Display all posts
        2. Display post by ID
        3. Display all users
        4. Display user profile
        5. Display posts belonging to a user
        6. Display comments belonging to a post
        7. Display post statistics
        8. Export posts to JSON file
        9. Inspect raw JSON dynamically
        10. Test the JSON formatter
        0. Exit

        """);
    Console.Write("Select an option: ");
}

static int? ReadId(string label)
{
    Console.Write($"{label}: ");

    if (int.TryParse(Console.ReadLine(), out int id) && id > 0)
    {
        return id;
    }

    Console.WriteLine("Enter a whole number greater than zero.");
    return null;
}

// Replaces missing, null or blank text when displaying.
static string Show(string? value) =>
    string.IsNullOrWhiteSpace(value) ? "(not provided)" : value;

static async Task<T?> GetDataAsync<T>(HttpClient client, string endpoint)
{
    using HttpResponseMessage response = await client.GetAsync(endpoint);

    response.EnsureSuccessStatusCode();

    string json = await response.Content.ReadAsStringAsync();

    return JsonSerializer.Deserialize<T>(json, JsonSettings.Read);
}

// A JSON "null" becomes an empty list, so callers never deal with null.
static async Task<List<T>> GetListAsync<T>(HttpClient client, string endpoint)
{
    return await GetDataAsync<List<T>>(client, endpoint) ?? new List<T>();
}

static void DisplayPosts(IEnumerable<Post> posts)
{
    int count = 0;

    foreach (Post post in posts)
    {
        Console.WriteLine("----------------------");
        Console.WriteLine($"Post ID: {post.Id}");
        Console.WriteLine($"User ID: {post.UserId}");
        Console.WriteLine($"Title:   {Show(post.Title)}");
        Console.WriteLine($"Body:    {Show(post.Body)}");
        count++;
    }

    Console.WriteLine(count == 0 ? "No posts found." : $"\n{count} post(s) shown.");
}

static void DisplayComments(List<Comment> comments)
{
    foreach (Comment comment in comments)
    {
        Console.WriteLine("----------------------");
        Console.WriteLine($"Comment ID: {comment.Id} (post {comment.PostId})");
        Console.WriteLine($"Name:       {Show(comment.Name)}");
        Console.WriteLine($"Email:      {Show(comment.Email)}");
        Console.WriteLine($"Body:       {Show(comment.Body)}");
    }

    Console.WriteLine(comments.Count == 0
        ? "No comments found."
        : $"\n{comments.Count} comment(s) shown.");
}

static void DisplayUserProfile(User user)
{
    Console.WriteLine($"Name:    {Show(user.Name)}");
    Console.WriteLine($"Email:   {Show(user.Email)}");
    Console.WriteLine($"Street:  {Show(user.Address?.Street)}");
    Console.WriteLine($"City:    {Show(user.Address?.City)}");
    Console.WriteLine($"Zipcode: {Show(user.Address?.Zipcode)}");
    Console.WriteLine($"Company: {Show(user.Company?.Name)}");
}

static void DisplayStatistics(List<Post> posts)
{
    if (posts.Count == 0)
    {
        Console.WriteLine("No posts, so there are no statistics.");
        return;
    }

    int distinctUsers = posts.Select(p => p.UserId).Distinct().Count();

    var groups = posts
        .GroupBy(p => p.UserId)
        .OrderByDescending(g => g.Count())
        .ThenBy(g => g.Key)
        .ToList();

    int highest = groups.First().Count();

    // Everyone who matches the highest count, so ties are not lost.
    var topUsers = groups.Where(g => g.Count() == highest).Select(g => g.Key);

    Console.WriteLine($"Total posts:    {posts.Count}");
    Console.WriteLine($"Distinct users: {distinctUsers}");
    Console.WriteLine($"Average posts:  {groups.Average(g => g.Count()):0.##}");

    Console.WriteLine("\nPosts per user");

    foreach (var group in groups)
    {
        Console.WriteLine($"User {group.Key,3}: {group.Count()}");
    }

    Console.WriteLine($"\nMost posts ({highest}): user(s) {string.Join(", ", topUsers)}");
}

static async Task ExportJsonAsync<T>(T data, string fileName)
{
    string json = JsonSerializer.Serialize(data, JsonSettings.Write);

    await File.WriteAllTextAsync(fileName, json);

    Console.WriteLine($"Saved to {Path.GetFullPath(fileName)}");
}

static async Task InspectJsonAsync(HttpClient client, string endpoint)
{
    // Accepts both "todos/1" and "https://...".
    if (string.IsNullOrWhiteSpace(endpoint) ||
        !Uri.TryCreate(client.BaseAddress, endpoint, out Uri? uri) ||
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
    {
        Console.WriteLine("Enter a relative endpoint or an http(s) URL.");
        return;
    }

    // This is an inspector, so show error responses instead of throwing.
    using HttpResponseMessage response = await client.GetAsync(uri);
    string content = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"Status: {(int)response.StatusCode} {response.ReasonPhrase}\n");
    Console.WriteLine(ResponseFormatter.PrettyJsonOrRaw(content));

    // Throws JsonException for non-JSON; the menu handler reports it.
    using JsonDocument document = JsonDocument.Parse(content);
    JsonElement root = document.RootElement;

    Console.WriteLine($"\nRoot type: {root.ValueKind}");

    switch (root.ValueKind)
    {
        case JsonValueKind.Object:
            DisplayProperties(root);
            break;

        case JsonValueKind.Array:
            const int limit = 5;
            int length = root.GetArrayLength();
            Console.WriteLine($"Items: {length}");

            int index = 0;
            foreach (JsonElement item in root.EnumerateArray().Take(limit))
            {
                Console.WriteLine($"\n[{index++}] {item.ValueKind}");

                if (item.ValueKind == JsonValueKind.Object) DisplayProperties(item);
                else Console.WriteLine($"  {item.GetRawText()}");
            }

            if (length > limit) Console.WriteLine($"\n...{length - limit} more not listed.");
            break;

        default:
            Console.WriteLine($"Value: {root.GetRawText()}");
            break;
    }
}

static void DisplayProperties(JsonElement element)
{
    foreach (JsonProperty property in element.EnumerateObject())
    {
        Console.WriteLine(
            $"  {property.Name} ({property.Value.ValueKind}): {property.Value}");
    }
}

static void TestFormatter()
{
    var samples = new (string Label, string Content)[]
    {
        ("Valid JSON", """{"id":1,"tags":["a","b"]}"""),
        ("Malformed JSON", """{"id":1,}"""),
        ("HTML", "<html><body>Error</body></html>"),
        ("XML", "<user><id>1</id></user>"),
        ("Plain text", "Service unavailable")
    };

    foreach (var sample in samples)
    {
        Console.WriteLine($"--- {sample.Label} ---");
        Console.WriteLine(ResponseFormatter.PrettyJsonOrRaw(sample.Content));
    }
}