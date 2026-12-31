using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ProjetoHotelAviao.Tests;

public class SecurityIntegrationTests : IClassFixture<TravelSysFactory>
{
    private readonly TravelSysFactory _factory;

    public SecurityIntegrationTests(TravelSysFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClient()
        => _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

    private static string LocalPath(string? location)
        => Uri.TryCreate(location, UriKind.Absolute, out var absolute) ? absolute.PathAndQuery : location ?? string.Empty;

    private static async Task<string> GetAntiforgeryTokenAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, $"Token antiforgery não encontrado em {url}");
        return match.Groups[1].Value;
    }

    private static async Task LoginAsync(HttpClient client, string email, string password = "Password1")
    {
        var token = await GetAntiforgeryTokenAsync(client, "/Account/Login");
        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["email"] = email,
            ["password"] = password,
            ["rememberMe"] = "false",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.DoesNotContain("/Account/Login", response.Headers.Location?.ToString() ?? string.Empty);
    }

    // ---------- TASK-01: ticket de voo só para o dono da reserva ----------

    [Fact]
    public async Task Ticket_DeReservaDeOutroUsuario_RedirecionaParaAccountIndexSemExibirDados()
    {
        var userA = await _factory.CreateUserAsync("task01_a@example.com", role: "User");
        var userB = await _factory.CreateUserAsync("task01_b@example.com", role: "User");
        var bookingId = await _factory.AddBookingAsync(userB.UserId, userB.Email, ticketNumber: "TK-OWNER-9876", airline: "OwnerAir");

        using var client = CreateClient();
        await LoginAsync(client, userA.Email);

        var response = await client.GetAsync($"/Flights/Ticket/{bookingId}");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = LocalPath(response.Headers.Location?.ToString());
        Assert.StartsWith("/Account", location);
        Assert.Contains("tab=bookings", location);

        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("TK-OWNER-9876", body);
        Assert.DoesNotContain("OwnerAir", body);

        var followed = await client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, followed.StatusCode);
        var followedHtml = await followed.Content.ReadAsStringAsync();
        Assert.DoesNotContain("TK-OWNER-9876", followedHtml);
        Assert.DoesNotContain("OwnerAir", followedHtml);
    }

    [Fact]
    public async Task Ticket_DoProprioUsuario_Retorna200ComOTicket()
    {
        var userB = await _factory.CreateUserAsync("task01_owner@example.com", role: "User");
        var bookingId = await _factory.AddBookingAsync(userB.UserId, userB.Email, ticketNumber: "TK-OWNER-9876", airline: "OwnerAir");

        using var client = CreateClient();
        await LoginAsync(client, userB.Email);

        var response = await client.GetAsync($"/Flights/Ticket/{bookingId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("GRU", html);
        Assert.Contains("GIG", html);
        Assert.Contains("9876", html);
    }

    // ---------- TASK-02: autorização e antiforgery em ações de escrita ----------

    [Fact]
    public async Task CompletePayment_SemAutenticacao_RedirecionaParaLogin()
    {
        using var client = CreateClient();

        var response = await client.PostAsync("/Flights/CompletePayment", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["flightId"] = "1",
            ["paymentType"] = "full"
        }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/Account/Login", LocalPath(response.Headers.Location?.ToString()));
    }

    [Theory]
    [InlineData("/Flights/Create")]
    [InlineData("/Hotels/Create")]
    public async Task Create_SemPapelAdmin_NaoAutoriza(string url)
    {
        var user = await _factory.CreateUserAsync($"task02_{Guid.NewGuid():N}@example.com", role: "User");
        using var client = CreateClient();
        await LoginAsync(client, user.Email);
        var token = await GetAntiforgeryTokenAsync(client, "/Account/Index");

        var response = await client.PostAsync(url, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token
        }));

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            return;
        }

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("/Account/AccessDenied", LocalPath(response.Headers.Location?.ToString()));
    }

    [Fact]
    public async Task AcaoDeEscrita_AutenticadoSemTokenAntiforgery_Retorna400()
    {
        var user = await _factory.CreateUserAsync("task02_csrf@example.com", role: "User");
        using var client = CreateClient();
        await LoginAsync(client, user.Email);

        var response = await client.PostAsync("/Cards/AddCard", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["cardNumber"] = "4242424242424242",
            ["expiryDate"] = "12/2035",
            ["nameOnCard"] = "Test User",
            ["country"] = "Brazil",
            ["saveCard"] = "true",
            ["returnUrl"] = "/Account/Index"
        }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- TASK-03: AddCard/DeleteCard não redirecionam para fora ----------

    [Theory]
    [InlineData("/Cards/AddCard")]
    [InlineData("/Cards/DeleteCard")]
    public async Task Cartoes_ReturnUrlExterno_NaoRedirecionaParaFora(string url)
    {
        var user = await _factory.CreateUserAsync($"task03_ext_{Guid.NewGuid():N}@example.com", role: "User");
        using var client = CreateClient();
        await LoginAsync(client, user.Email);
        var token = await GetAntiforgeryTokenAsync(client, "/Account/Index");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["returnUrl"] = "https://evil.example",
            ["id"] = "0"
        };
        if (url.EndsWith("AddCard", StringComparison.Ordinal))
        {
            form["cardNumber"] = "4242424242424242";
            form["expiryDate"] = "12/2035";
            form["nameOnCard"] = "Test User";
            form["country"] = "Brazil";
            form["saveCard"] = "true";
        }

        var response = await client.PostAsync(url, new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = LocalPath(response.Headers.Location?.ToString());
        Assert.DoesNotContain("evil.example", location);
        Assert.StartsWith("/Account", location);
    }

    [Theory]
    [InlineData("/Cards/AddCard")]
    [InlineData("/Cards/DeleteCard")]
    public async Task Cartoes_ReturnUrlLocal_RedirecionaParaUrlLocal(string url)
    {
        var user = await _factory.CreateUserAsync($"task03_local_{Guid.NewGuid():N}@example.com", role: "User");
        using var client = CreateClient();
        await LoginAsync(client, user.Email);
        var token = await GetAntiforgeryTokenAsync(client, "/Account/Index");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["returnUrl"] = "/Account/Index",
            ["id"] = "0"
        };
        if (url.EndsWith("AddCard", StringComparison.Ordinal))
        {
            form["cardNumber"] = "4242424242424242";
            form["expiryDate"] = "12/2035";
            form["nameOnCard"] = "Test User";
            form["country"] = "Brazil";
            form["saveCard"] = "true";
        }

        var response = await client.PostAsync(url, new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Index", LocalPath(response.Headers.Location?.ToString()));
    }
}
