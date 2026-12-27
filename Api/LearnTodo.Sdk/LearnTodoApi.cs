namespace LearnTodo.Sdk;

using Common.HttpClient;
using Common.Sdk.HttpClient;
using LearnTodo.Sdk.Models.Auth;
using LearnTodo.Sdk.Models.Todos;
using LearnTodo.Sdk.Routes;
using Microsoft.Extensions.Options;

/// <summary>
///     HTTP client of the LearnTodo API.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "HTTP Client wrapper")]
public class LearnTodoApi(
    IOptions<JsonHttpClientSettings> settings,
    IOptions<LearnTodoHttpClientSettings> sdkClientSettings)
    : SdkHttpClient<LearnTodoHttpClientSettings>(settings, sdkClientSettings), ILearnTodoApi
{
    private readonly Uri _loginMethod = new(AuthRoutes.Login, UriKind.Relative);
    private readonly Uri _todosMethod = new(LearnTodoHttpClientSettings.TodosMethodName, UriKind.Relative);

    /// <inheritdoc />
    public Task<LoginResponse> Login(LoginRequest request)
    {
        return Post<LoginRequest, LoginResponse>(_loginMethod, request)!;
    }

    /// <inheritdoc />
    public async Task<TodoResponse[]> GetTodos()
    {
        return await Get<TodoResponse[]>(_todosMethod).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public Task<TodoResponse> CreateTodo(CreateTodoRequest request)
    {
        return Post<CreateTodoRequest, TodoResponse>(_todosMethod, request)!;
    }

    /// <inheritdoc />
    public Task<SetTodoStatusResponse> SetTodoStatus(Guid id, SetTodoStatusRequest request)
    {
        var path = new Uri(TodoRoutes.StatusPath(id), UriKind.Relative);
        return Put<SetTodoStatusRequest, SetTodoStatusResponse>(path, request)!;
    }

    /// <inheritdoc />
    public Task<DeleteTodoResponse> DeleteTodo(Guid id)
    {
        var path = new Uri(TodoRoutes.TodoPath(id), UriKind.Relative);
        return Delete<DeleteTodoResponse>(path)!;
    }
}
