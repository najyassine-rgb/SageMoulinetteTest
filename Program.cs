using System.Text.Json;

Console.WriteLine("Starting Sage customer sync...");

var dbService = new DatabaseService();
var apiService = new ApiService();

var customers = dbService.GetCustomers();

foreach (var customer in customers)
{
    Console.WriteLine($"Processing {customer.Name}");

    await apiService.SendCustomer(customer);
}

Console.WriteLine("Sync finished.");

//Console.WriteLine("Starting Sage customer sync...");

//var apiService = new ApiService();

//var customers = new List<Customer>
//{
//    new Customer { CustomerId="C001", Name="Ahmed", Phone="22111111"},
//    new Customer { CustomerId="C002", Name="Sara", Phone="55123456"}
//};

//foreach (var customer in customers)
//{
//    await apiService.SendCustomer(customer);
//}

//Console.WriteLine("Sync finished.");