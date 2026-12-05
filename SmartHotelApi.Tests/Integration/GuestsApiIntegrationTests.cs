
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartHotel.Infrastructure.Persistence;
using SmartHotel.Application.Guests.Dtos;
using SmartHotel.Domain.Entities;

namespace SmartHotelApi.Tests.Integration;

[CollectionDefinition("API integration tests", DisableParallelization = true)]
public class ApiIntegrationTestCollection
{
}

[Collection("API integration tests")]
public class GuestsApiIntegrationTests : IClassFixture<CustomApiFactory>, IAsyncLifetime
{
    private readonly CustomApiFactory _factory;
    private readonly HttpClient _client;

    public GuestsApiIntegrationTests(CustomApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<HotelDbContext>();

        await db.Database.EnsureCreatedAsync();
        await db.Guests.ExecuteDeleteAsync();
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    private void Authenticate()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test");
    }

    private static GuestRequestDto CreateGuestRequest(string email = "integration@example.com")
    {
        return new GuestRequestDto
        {
            FirstName = "Integration",
            LastName = "Guest",
            Email = email,
            PhoneNumber = "+91 9876543210",
            Nationality = "Indian"
        };
    }

    [Fact]
    public async Task GetGuests_WithoutAuthentication_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/Guests");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GuestCrud_CreateGetUpdateDelete_Works()
    {
        Authenticate();

        // CREATE
        var createResponse = await _client.PostAsJsonAsync(
            "/api/Guests",
            CreateGuestRequest());

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdGuest =
            await createResponse.Content.ReadFromJsonAsync<GuestResponseDto>();

        Assert.NotNull(createdGuest);
        Assert.True(createdGuest.Id > 0);
        Assert.Equal("integration@example.com", createdGuest.Email);

        // GET
        var getResponse = await _client.GetAsync(
            $"/api/Guests/{createdGuest.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var retrievedGuest =
            await getResponse.Content.ReadFromJsonAsync<GuestResponseDto>();

        Assert.NotNull(retrievedGuest);
        Assert.Equal(createdGuest.Id, retrievedGuest.Id);

        // UPDATE
        var updateRequest = CreateGuestRequest();
        updateRequest.FirstName = "Updated";

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/Guests/{createdGuest.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var updatedResponse = await _client.GetAsync(
            $"/api/Guests/{createdGuest.Id}");

        var updatedGuest =
            await updatedResponse.Content.ReadFromJsonAsync<GuestResponseDto>();

        Assert.NotNull(updatedGuest);
        Assert.Equal("Updated", updatedGuest.FirstName);

        // DELETE
        var deleteResponse = await _client.DeleteAsync(
            $"/api/Guests/{createdGuest.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var deletedResponse = await _client.GetAsync(
            $"/api/Guests/{createdGuest.Id}");

        Assert.Equal(HttpStatusCode.NotFound, deletedResponse.StatusCode);
    }

    [Fact]
    public async Task CreateGuest_WithInvalidEmail_ReturnsBadRequest()
    {
        Authenticate();

        var request = CreateGuestRequest("not-an-email");

        var response = await _client.PostAsJsonAsync(
            "/api/Guests",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateGuest_WithDuplicateEmail_ReturnsConflict()
    {
        Authenticate();

        var request = CreateGuestRequest();

        var firstResponse = await _client.PostAsJsonAsync(
            "/api/Guests",
            request);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var secondResponse = await _client.PostAsJsonAsync(
            "/api/Guests",
            request);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }
}

public class CustomApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    "Test",
                    _ => { });
        });
    }
}

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "integration-test-user"),
            new Claim(ClaimTypes.Name, "IntegrationTestUser"),
            new Claim("Department", "Reservations")
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
