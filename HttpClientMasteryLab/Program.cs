using System.Net.Http;

HttpClient client = new HttpClient();

client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");


using HttpResponseMessage response = await client.GetAsync("post/1");

using HttpResponseMessage posts =
    await client.GetAsync("posts/1");

using HttpResponseMessage users =
    await client.GetAsync("users/1");

using HttpResponseMessage comments =
    await client.GetAsync("comments/1");

Console.WriteLine("POST:");
Console.WriteLine(
    await posts.Content.ReadAsStringAsync());

Console.WriteLine("\nUSER:");
Console.WriteLine(
    await users.Content.ReadAsStringAsync());

Console.WriteLine("\nCOMMENT:");
Console.WriteLine(
    await comments.Content.ReadAsStringAsync());



string body = await response.Content.ReadAsStringAsync();

Console.WriteLine("Status Code");
Console.WriteLine((int)response.StatusCode);

Console.WriteLine("\nReason Phrase");
Console.WriteLine(response.ReasonPhrase);

Console.WriteLine("\nHTTP Version");
Console.WriteLine(response.Version);

Console.WriteLine("\nResponse Headers");
Console.WriteLine(response.Headers);

Console.WriteLine("\nContent Headers");
Console.WriteLine(response.Content.Headers);

Console.WriteLine("\nResponse Body");
Console.WriteLine(body);