using System.Text;
using System.Text.Json;

public class ApiService
{
    private readonly HttpClient client = new HttpClient();

    public async Task SendCustomer(Customer customer)
    {
        try
        {
            var json = JsonSerializer.Serialize(customer);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "https://jsonplaceholder.typicode.com/posts",
                content);

            Console.WriteLine($"Sent {customer.Name} - {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending {customer.Name}: {ex.Message}");
        }
    }
}