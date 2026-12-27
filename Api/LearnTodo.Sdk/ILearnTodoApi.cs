namespace LearnTodo.Sdk;

using LearnTodo.Sdk.Models.Auth;
using LearnTodo.Sdk.Models.Todos;

/// <summary>
///     Client of the LearnTodo API. Each feature adds its methods here.
/// </summary>
public interface ILearnTodoApi
{
    /// <summary>Signs a user in. Anyone may call it.</summary>
    /// <param name="request">The user name and password.</param>
    /// <returns>The token, or a failure coded <c>invalidCredentials</c>.</returns>
    Task<LoginResponse> Login(LoginRequest request);

    /// <summary>Gets all todos.</summary>
    /// <returns>The todos, in the order they were added.</returns>
    Task<TodoResponse[]> GetTodos();

    /// <summary>Creates a todo.</summary>
    /// <param name="request">The todo to create.</param>
    /// <returns>The created todo.</returns>
    Task<TodoResponse> CreateTodo(CreateTodoRequest request);

    /// <summary>Marks a todo done or not done.</summary>
    /// <param name="id">The todo identifier.</param>
    /// <param name="request">The state to set.</param>
    /// <returns>The todo, or a failure coded <c>notFound</c> when there is no such todo.</returns>
    Task<SetTodoStatusResponse> SetTodoStatus(Guid id, SetTodoStatusRequest request);

    /// <summary>Deletes a todo.</summary>
    /// <param name="id">The todo identifier.</param>
    /// <returns>Success, or a failure coded <c>notFound</c> when there is no such todo.</returns>
    Task<DeleteTodoResponse> DeleteTodo(Guid id);
}
