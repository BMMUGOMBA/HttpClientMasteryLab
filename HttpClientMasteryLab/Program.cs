using System.Net.Http;

HttpClient client = new HttpClient();

string url = "https://jsonplaceholder.typicode.com/posts/1";

HttpResponseMessage response = await client.GetAsync(url);

Console.WriteLine(response);