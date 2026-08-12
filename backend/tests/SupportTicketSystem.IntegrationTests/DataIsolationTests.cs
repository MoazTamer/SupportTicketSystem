using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace SupportTicketSystem.IntegrationTests;

public class DataIsolationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public DataIsolationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AnonymousRequest_ToTickets_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/tickets");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Customer_CannotSeeAnotherCustomersTicket_Returns404()
    {
        var customer1 = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer1@supportdesk.com", "Customer@123");
        var createResponse = await customer1.PostAsJsonAsync("/api/tickets", new
        {
            title = "Isolation test ticket",
            description = "Only customer1 should be able to see this.",
            priority = "Low"
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<TicketDetailResponse>();

        var customer2 = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer2@supportdesk.com", "Customer@123");
        var getResponse = await customer2.GetAsync($"/api/tickets/{created!.Id}");

        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Customer_SearchResults_NeverIncludeOtherCustomersTickets()
    {
        var customer1 = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer1@supportdesk.com", "Customer@123");
        var customer2 = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer2@supportdesk.com", "Customer@123");

        await customer1.PostAsJsonAsync("/api/tickets", new { title = "C1 ticket", description = "desc", priority = "Low" });

        var listForCustomer2 = await customer2.GetFromJsonAsync<PagedResponse>("/api/tickets?pageSize=100");

        listForCustomer2!.Items.Should().OnlyContain(t => t.CreatedByName != null); 
        listForCustomer2.Items.Should().NotContain(t => t.Title == "C1 ticket");
    }

    [Fact]
    public async Task Customer_CannotChangeTicketPriority_Returns403()
    {
        var customer1 = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer1@supportdesk.com", "Customer@123");
        var createResponse = await customer1.PostAsJsonAsync("/api/tickets", new
        {
            title = "Priority isolation test",
            description = "desc",
            priority = "Low"
        });
        var created = await createResponse.Content.ReadFromJsonAsync<TicketDetailResponse>();

        var response = await customer1.PutAsJsonAsync($"/api/tickets/{created!.Id}/priority", new
        {
            priority = "Critical",
            rowVersion = created.RowVersion
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task NonAdmin_CannotAccessDashboard_Returns403()
    {
        var agent = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "agent1@supportdesk.com", "Agent@123");

        var response = await agent.GetAsync("/api/dashboard/summary");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Admin_CanAccessDashboard_Returns200()
    {
        var admin = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "admin@supportdesk.com", "Admin@123");

        var response = await admin.GetAsync("/api/dashboard/summary");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@supportdesk.com",
            password = "WrongPassword123"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private record TicketDetailResponse(int Id, string RowVersion);
    private record TicketListItem(string Title, string? CreatedByName);
    private record PagedResponse(List<TicketListItem> Items, int TotalCount);
}
