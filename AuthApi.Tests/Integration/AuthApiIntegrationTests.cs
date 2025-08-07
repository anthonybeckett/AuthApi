using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AuthApi.Tests.Integration;

public class AuthApiIntegrationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Register_Login_And_GetMe_Works()
    {
        var client = factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync("/register", new
        {
            Email = "test@example.com",
            Password = "MySecurePassword1!",
        });

        registerResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync("/login", new
        {
            Email = "test@example.com",
            Password = "MySecurePassword1!"
        });

        loginResponse.EnsureSuccessStatusCode();

        var loginContent = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        loginContent.Should().NotBeNull();
        var token = loginContent?.AccessToken;

        var authClient = factory.CreateClient();
        authClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var meResponse = await authClient.GetAsync("/me");
        meResponse.EnsureSuccessStatusCode();

        var me = await meResponse.Content.ReadFromJsonAsync<MeResponse>();
        me!.Username.Should().Be("test@example.com");
    }
}

public class LoginResponse
{
    public string? AccessToken { get; set; }
}

public class MeResponse
{
    public string? Username { get; set; }
}