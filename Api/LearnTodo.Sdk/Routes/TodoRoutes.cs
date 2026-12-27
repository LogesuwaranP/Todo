namespace LearnTodo.Sdk.Routes;

/// <summary>
///     Relative routes of the todo endpoints, shared by the API controllers and the SDK client.
/// </summary>
public static class TodoRoutes
{
    /// <summary>Base route for todo endpoints (GET lists, POST creates).</summary>
    public const string Base = "todos";

    /// <summary>Controller template of one todo, relative to <see cref="Base" /> (DELETE removes it).</summary>
    public const string ById = "{id:guid}";

    /// <summary>Controller template of a todo's done state, relative to <see cref="Base" /> (PUT sets it).</summary>
    public const string Status = ById + "/status";

    /// <summary>Builds the path of one todo.</summary>
    /// <param name="id">The todo identifier.</param>
    /// <returns>The relative path.</returns>
    public static string TodoPath(Guid id) => $"{Base}/{id}";

    /// <summary>Builds the path of a todo's done state.</summary>
    /// <param name="id">The todo identifier.</param>
    /// <returns>The relative path.</returns>
    public static string StatusPath(Guid id) => $"{TodoPath(id)}/status";
}
