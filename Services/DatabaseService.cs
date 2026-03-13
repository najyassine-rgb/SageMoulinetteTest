using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class DatabaseService
{
    private readonly string connectionString;

    public DatabaseService()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        connectionString = config.GetConnectionString("DefaultConnection");
    }

    public List<Customer> GetCustomers()
    {
        var customers = new List<Customer>();

        using var connection = new SqlConnection(connectionString);

        connection.Open();

        string query = "SELECT Id, Name, Phone FROM Clients";

        using var command = new SqlCommand(query, connection);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            customers.Add(new Customer
            {
                CustomerId = reader["Id"]?.ToString(),
                Name = reader["Name"]?.ToString(),
                Phone = reader["Phone"]?.ToString()
            });
        }

        return customers;
    }
}