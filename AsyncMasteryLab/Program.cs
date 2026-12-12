using System.Diagnostics;
using System.Net.Http;
using AsyncMasteryLab.Models;

using var client = new HttpClient
{
    BaseAddress = new Uri(
        "https://jsonplaceholder.typicode.com/"),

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
    Console.WriteLine("==================================");
    Console.WriteLine("   CONCURRENT API REQUEST EXECUTOR");
    Console.WriteLine("==================================");
    Console.WriteLine();
    Console.WriteLine("1. Execute sequential requests");
    Console.WriteLine("2. Execute concurrent requests");
    Console.WriteLine("3. Compare execution performance");
    Console.WriteLine("4. Display results as they complete");
    Console.WriteLine("0. Exit");
    Console.WriteLine();
    Console.Write("Select an option: ");

    string? choice = Console.ReadLine()?.Trim();
}