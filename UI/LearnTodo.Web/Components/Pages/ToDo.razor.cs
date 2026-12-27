using LearnTodo.Models;
using LearnTodo.Sdk;
using LearnTodo.Sdk.Models;
using Microsoft.AspNetCore.Components;

namespace LearnTodo.Components.Pages;

public partial class ToDo
{
    [Inject]
    private ILearnTodoApi Api { get; set; } = default!;

    [Inject]
    private TokenStore TokenStore { get; set; } = default!;

    private readonly LoginFormModel login = new();
    private TodoFormModel newItem = new();
    private IReadOnlyList<TodoItem> todos = [];
    private string? error;

    protected override async Task OnInitializedAsync()
    {
        if (TokenStore.Token is not null)
        {
            await CallApi(() => Task.CompletedTask);
        }
    }

    private async Task Login()
    {
        await CallApi(async () =>
        {
            if (!await Api.LoginAsync(new LoginRequest(login.UserName, login.Password)))
            {
                error = "Wrong user name or password.";
            }
        });
        login.Password = string.Empty;
    }

    private void Logout()
    {
        Api.Logout();
        todos = [];
    }

    private Task AddTodo() => CallApi(async () =>
    {
        await Api.AddTodoAsync(new CreateTodoRequest(newItem.Title, newItem.Description));
        newItem = new();
    });

    private Task Toggle(Guid id) => CallApi(() => Api.ToggleTodoAsync(id));

    private Task Delete(Guid id) => CallApi(() => Api.DeleteTodoAsync(id));

    // Runs an API call, then reloads the list if signed in.
    private async Task CallApi(Func<Task> call)
    {
        error = null;
        try
        {
            await call();
            if (TokenStore.Token is not null)
            {
                todos = await Api.GetTodosAsync();
            }
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            Logout();
            error = "Your session ended. Please sign in again.";
        }
        catch (HttpRequestException ex)
        {
            error = $"The API call failed: {ex.Message}";
        }
    }
}
