using System.Net.Http;

HttpClient client = new HttpClient();

string url = "https://jsonplaceholder.typicode.com/posts/1";

using HttpResponseMessage response = await client.GetAsync(url);

string body = await response.Content.ReadAsStringAsync();

Console.WriteLine(body);