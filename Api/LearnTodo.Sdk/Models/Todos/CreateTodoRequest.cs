namespace LearnTodo.Sdk.Models.Todos;

/// <summary>Request to create a todo.</summary>
[DebuggerDisplay("{Title}")]
public class CreateTodoRequest
{
    /// <summary>What needs doing.</summary>
    [Required]
    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    /// <summary>The details, if any.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
