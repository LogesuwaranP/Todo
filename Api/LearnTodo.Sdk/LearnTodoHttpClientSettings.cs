namespace LearnTodo.Sdk;

/// <summary>
///     HTTP client settings of the LearnTodo API, read from the <c>LearnTodo</c> configuration section.
/// </summary>
public class LearnTodoHttpClientSettings
{
    /// <summary>Base address of the API.</summary>
    public Uri? BaseUri { get; set; }
}
