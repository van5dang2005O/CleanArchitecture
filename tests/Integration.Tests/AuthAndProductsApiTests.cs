using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CleanArchitecture.Application.Auth.Commands.Login;
using CleanArchitecture.Application.Auth.Commands.Register;
using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Products.Commands.CreateProduct;
using CleanArchitecture.Application.Products.Dtos;
using FluentAssertions;
using Xunit;

namespace CleanArchitecture.Integration.Tests;

public class AuthAndProductsApiTests : IClassFixture<IntegrationTestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthAndProductsApiTests(IntegrationTestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ThenLogin_ReturnsAccessToken()
    {
        var username = $"user_{Guid.NewGuid():N}"[..20];
        var register = new RegisterCommand
        {
            Username = username,
            Email = $"{username}@example.com",
            Password = "Passw0rd!"
        };

        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", register);
        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var login = new LoginCommand { Username = username, Password = "Passw0rd!" };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", login);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResultDto>();
        auth.Should().NotBeNull();
        auth!.AccessToken.Should().NotBeNullOrWhiteSpace();
        auth.RefreshToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_AsSeededAdmin_CanCreateAndListProducts()
    {
        var login = new LoginCommand { Username = "admin", Password = "Admin@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", login);
        loginResponse.EnsureSuccessStatusCode();

        var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResultDto>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);

        var createCommand = new CreateProductCommand
        {
            Name = "Integration Test Product",
            Sku = $"SKU{Guid.NewGuid():N}"[..12],
            Price = 42m,
            Currency = "USD",
            StockQuantity = 10
        };

        var createResponse = await _client.PostAsJsonAsync("/api/products", createCommand);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var listResponse = await _client.GetAsync("/api/products?pageNumber=1&pageSize=50");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var page = await listResponse.Content.ReadFromJsonAsync<PaginatedList<ProductDto>>();
        page.Should().NotBeNull();
        page!.Items.Should().Contain(p => p.Sku == createCommand.Sku.ToUpperInvariant());
    }

    [Fact]
    public async Task GetProducts_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/products");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var login = new LoginCommand { Username = "admin", Password = "WrongPassword!" };
        var response = await _client.PostAsJsonAsync("/api/auth/login", login);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
