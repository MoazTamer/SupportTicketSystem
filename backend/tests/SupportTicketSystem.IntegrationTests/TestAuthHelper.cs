using System.Net.Http.Json;
using System.Text.Json;

namespace SupportTicketSystem.IntegrationTests;

public static class TestAuthHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task<string> LoginAndGetAccessTokenAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
        return body.GetProperty("accessToken").GetString()!;
    }

    public static async Task<HttpClient> CreateAuthenticatedClientAsync(TestWebApplicationFactory factory, string email, string password)
    {
        var client = factory.CreateClient();
        var token = await LoginAndGetAccessTokenAsync(client, email, password);
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
