namespace LearnTodo.Sdk;

using LearnTodo.Sdk.Models;

/// <summary>
///     Client of the LearnTodo API.
/// </summary>
public interface ILearnTodoApi
{
    /// <summary>Signs in and keeps the token. Returns <c>false</c> for wrong credentials.</summary>
    Task<bool> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Forgets the token.</summary>
    void Logout();

    /// <summary>Gets all todos.</summary>
    Task<IReadOnlyList<TodoItem>> GetTodosAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a todo.</summary>
    Task<TodoItem> AddTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);

    /// <summary>Flips the done state of a todo.</summary>
    Task ToggleTodoAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Deletes a todo.</summary>
    Task DeleteTodoAsync(Guid id, CancellationToken cancellationToken = default);
}
