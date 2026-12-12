using System.Linq.Expressions;
using System.Text.Json;
using JsonMasteryLab.Models;

Customer customer = new Customer
{
    Id = 1001,
    Name = "John Smith",
    Balance = 2500.50m,
    IsActive = true
};

var options = new JsonSerializerOptions
{
    WriteIndented = true
};

string json = JsonSerializer.Serialize(customer,options);
Console.WriteLine(json);