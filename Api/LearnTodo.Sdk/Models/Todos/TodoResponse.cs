namespace LearnTodo.Sdk.Models.Todos;

/// <summary>
///     A todo.
/// </summary>
[DebuggerDisplay("{Title}")]
public class TodoResponse
{
    /// <summary>Gets the todo identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    /// <summary>Gets what needs doing.</summary>
    [Required]
    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    /// <summary>Gets the details; <c>null</c> when there are none.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>Gets a value indicating whether the todo is done.</summary>
    [JsonPropertyName("isDone")]
    public bool IsDone { get; set; }
}
