using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace SupportTicketSystem.IntegrationTests;

public class TicketWorkflowTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public TicketWorkflowTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task FullLifecycle_Create_Assign_Progress_Resolve_CustomerCloses()
    {
        var customer = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer1@supportdesk.com", "Customer@123");
        var admin = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "admin@supportdesk.com", "Admin@123");
        var agent = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "agent1@supportdesk.com", "Agent@123");

        var createResponse = await customer.PostAsJsonAsync("/api/tickets", new
        {
            title = "Workflow test ticket",
            description = "End to end lifecycle check",
            priority = "Medium"
        });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var ticket = await createResponse.Content.ReadFromJsonAsync<TicketDto>();
        ticket!.Status.Should().Be("Open");

        var agentsResponse = await admin.GetFromJsonAsync<List<UserDto>>("/api/users/agents");
        var agent1 = agentsResponse!.Single(a => a.Email == "agent1@supportdesk.com");

        var assignResponse = await admin.PutAsJsonAsync($"/api/tickets/{ticket.Id}/assign", new
        {
            agentUserId = agent1.Id,
            rowVersion = ticket.RowVersion
        });
        assignResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var assigned = await assignResponse.Content.ReadFromJsonAsync<TicketDto>();
        assigned!.AssignedAgentName.Should().Contain("Sara");

        var inProgressResponse = await agent.PutAsJsonAsync($"/api/tickets/{ticket.Id}/status", new
        {
            status = "InProgress",
            rowVersion = assigned.RowVersion
        });
        inProgressResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var inProgress = await inProgressResponse.Content.ReadFromJsonAsync<TicketDto>();

        var resolvedResponse = await agent.PutAsJsonAsync($"/api/tickets/{ticket.Id}/status", new
        {
            status = "Resolved",
            rowVersion = inProgress!.RowVersion
        });
        resolvedResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var resolved = await resolvedResponse.Content.ReadFromJsonAsync<TicketDto>();
        resolved!.Status.Should().Be("Resolved");

        var closedResponse = await customer.PutAsJsonAsync($"/api/tickets/{ticket.Id}/status", new
        {
            status = "Closed",
            rowVersion = resolved.RowVersion
        });
        closedResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var closed = await closedResponse.Content.ReadFromJsonAsync<TicketDto>();
        closed!.Status.Should().Be("Closed");

        var finalGet = await admin.GetAsync($"/api/tickets/{ticket.Id}");
        finalGet.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UpdateStatus_WithStaleRowVersion_Returns409Conflict()
    {
        var customer = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "customer2@supportdesk.com", "Customer@123");

        var createResponse = await customer.PostAsJsonAsync("/api/tickets", new
        {
            title = "Concurrency test ticket",
            description = "desc",
            priority = "Low"
        });
        var ticket = await createResponse.Content.ReadFromJsonAsync<TicketDto>();

        var staleRowVersion = Convert.ToBase64String(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });

        var admin = await TestAuthHelper.CreateAuthenticatedClientAsync(_factory, "admin@supportdesk.com", "Admin@123");
        var response = await admin.PutAsJsonAsync($"/api/tickets/{ticket!.Id}/priority", new
        {
            priority = "High",
            rowVersion = staleRowVersion
        });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    private record TicketDto(int Id, string Status, string RowVersion, string? AssignedAgentName);
    private record UserDto(int Id, string Email);
}
