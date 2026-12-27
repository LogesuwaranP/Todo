namespace LearnTodo.Sdk;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using LearnTodo.Sdk.Models;

/// <summary>
///     HTTP client of the LearnTodo API.
/// </summary>
public class LearnTodoApi(HttpClient httpClient, TokenStore tokenStore) : ILearnTodoApi
{
    /// <inheritdoc />
    public async Task<bool> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);
        tokenStore.Token = login!.Token;
        return true;
    }

    /// <inheritdoc />
    public void Logout() => tokenStore.Token = null;

    /// <inheritdoc />
    public async Task<IReadOnlyList<TodoItem>> GetTodosAsync(CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, "api/todos", null, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<TodoItem>>(cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task<TodoItem> AddTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, "api/todos", JsonContent.Create(request), cancellationToken);
        return (await response.Content.ReadFromJsonAsync<TodoItem>(cancellationToken))!;
    }

    /// <inheritdoc />
    public async Task ToggleTodoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Put, $"api/todos/{id}/toggle", null, cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteTodoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, $"api/todos/{id}", null, cancellationToken);
    }

    // The token is added here, not in a DelegatingHandler: handlers live in their own DI scope
    // and would not see the signed-in user's TokenStore.
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string uri, HttpContent? content, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, uri) { Content = content };
        if (tokenStore.Token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenStore.Token);
        }

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return response;
    }
}
