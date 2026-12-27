using LearnTodo.Models;
using LearnTodo.Sdk;
using LearnTodo.Sdk.Models;
using LearnTodo.Sdk.Models.Auth;
using LearnTodo.Sdk.Models.Todos;
using LearnTodo.Services.Authentication;
using Microsoft.AspNetCore.Components;

namespace LearnTodo.Components.Pages;

public partial class ToDo
{
    [Inject]
    private ILearnTodoApi Api { get; set; } = default!;

    [Inject]
    private TokenStore Tokens { get; set; } = default!;

    private readonly LoginFormModel login = new();
    private TodoFormModel newItem = new();
    private IReadOnlyList<TodoResponse> todos = [];
    private string? error;

    protected override async Task OnInitializedAsync()
    {
        if (Tokens.Token is not null)
        {
            await CallApi(() => Task.CompletedTask);
        }
    }

    private async Task Login()
    {
        await CallApi(async () =>
        {
            var response = await Api.Login(new LoginRequest { UserName = login.UserName, Password = login.Password });
            Tokens.Token = response.Entity;
            error = response.ErrorDetail?.Message;
        });
        login.Password = string.Empty;
    }

    private void Logout()
    {
        Tokens.Token = null;
        todos = [];
    }

    private Task AddTodo() => CallApi(async () =>
    {
        await Api.CreateTodo(new CreateTodoRequest { Title = newItem.Title, Description = newItem.Description });
        newItem = new();
    });

    private Task Toggle(TodoResponse todo) => CallApi(async () =>
    {
        var response = await Api.SetTodoStatus(todo.Id, new SetTodoStatusRequest { IsDone = !todo.IsDone });
        error = response.ErrorDetail?.Message;
    });

    private Task Delete(Guid id) => CallApi(async () =>
    {
        var response = await Api.DeleteTodo(id);
        error = response.ErrorDetail?.Message;
    });

    // Runs an API call, then reloads the list if signed in.
    private async Task CallApi(Func<Task> call)
    {
        error = null;
        try
        {
            await call();
            if (Tokens.Token is not null)
            {
                todos = await Api.GetTodos();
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
