namespace LearnTodo.Sdk.Models.Todos;

/// <summary>Request to mark a todo done or not done.</summary>
[DebuggerDisplay("IsDone: {IsDone}")]
public class SetTodoStatusRequest
{
    /// <summary><c>true</c> marks the todo done.</summary>
    [JsonRequired]
    [JsonPropertyName("isDone")]
    public bool IsDone { get; set; }
}
