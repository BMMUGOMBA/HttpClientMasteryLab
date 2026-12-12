using System.Net.Http;

using HttpClient client = new HttpClient();

client.BaseAddress =
    new Uri("https://jsonplaceholder.typicode.com/");

while (true)
{
    Console.WriteLine("\nINTERACTIVE API EXPLORER");
    Console.WriteLine("########################");
    Console.WriteLine();

    Console.WriteLine("1. Get all posts");
    Console.WriteLine("2. Get post by ID");
    Console.WriteLine("3. Get all users");
    Console.WriteLine("4. Get user by ID");
    Console.WriteLine("5. Get posts by User ID");
    Console.WriteLine("6. Get all comments");
    Console.WriteLine("7. Get comments by Post ID");
    Console.WriteLine("0. Exit");

    Console.Write("\nSelect an option: ");

    string? option = Console.ReadLine();

    string endpoint;

    switch (option)
    {
        case "1":
            endpoint = "posts";
            break;

        case "2":
        {
            Console.Write("Enter Post ID: ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int id) || id <= 0)
            {
                Console.WriteLine("Invalid Post ID.");
                continue;
            }

            endpoint = $"posts/{id}";
            break;
        }

        case "3":
            endpoint = "users";
            break;

        case "4":
        {
            Console.Write("Enter User ID: ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int id) || id <= 0)
            {
                Console.WriteLine("Invalid User ID.");
                continue;
            }

            endpoint = $"users/{id}";
            break;
        }

        case "5":
        {
            Console.Write("Enter User ID: ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int id) || id <= 0)
            {
                Console.WriteLine("Invalid User ID.");
                continue;
            }

            endpoint = $"posts?userId={id}";
            break;
        }

        case "6":
            endpoint = "comments";
            break;

        case "7":
        {
            Console.Write("Enter Post ID: ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int id) || id <= 0)
            {
                Console.WriteLine("Invalid Post ID.");
                continue;
            }

            endpoint = $"comments?postId={id}";
            break;
        }

        case "0":
        case null:
            Console.WriteLine("Exiting application...");
            return;

        default:
            Console.WriteLine("Invalid option.");
            continue;
    }

    await DisplayResponseAsync(client, endpoint);

    Console.WriteLine("\nPress Enter to continue...");
    Console.ReadLine();
}


static async Task DisplayResponseAsync(
    HttpClient client,
    string endpoint)
{
    using HttpResponseMessage response =
        await client.GetAsync(endpoint);

    string body =
        await response.Content.ReadAsStringAsync();

    Console.WriteLine("\nStatus Code:");
    Console.WriteLine((int)response.StatusCode);

    Console.WriteLine("\nReason Phrase:");
    Console.WriteLine(response.ReasonPhrase);

    Console.WriteLine("\nResponse Body:");
    Console.WriteLine(body);
}