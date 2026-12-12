using System.Text.Json;
using JsonMasteryLab.Models;

string json = """
{
    "Id": 1001,
    "Name": "John Smith",
    "Balance": 2500.50,
    "IsActive": true
}
""";

Customer? customer =
    JsonSerializer.Deserialize<Customer>(json);

if (customer is not null)
{
    Console.WriteLine($"ID: {customer.Id}");
    Console.WriteLine($"Name: {customer.Name}");
    Console.WriteLine($"Balance: {customer.Balance}");
    Console.WriteLine($"Active: {customer.IsActive}");
}