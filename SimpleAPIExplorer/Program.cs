using System.Net.Http;

HttpClient client = new HttpClient();

string url;

Console.WriteLine("Please enter an API URL");

url = Console.ReadLine() ?? string.Empty;

using HttpResponseMessage response = await client.GetAsync(url);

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