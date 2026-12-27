namespace LearnTodo.Sdk.Models.Todos;

using LearnTodo.Sdk.Models;

/// <summary>The outcome of <c>SetTodoStatus</c>: the todo on success, or why it failed.</summary>
[DebuggerDisplay("IsSuccessful: {IsSuccessful}")]
public class SetTodoStatusResponse : ApiResponseBase
{
    /// <summary>Initializes a new instance of the <see cref="SetTodoStatusResponse" /> class for deserialization.</summary>
    [JsonConstructor]
    public SetTodoStatusResponse()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="SetTodoStatusResponse" /> class for a success.</summary>
    /// <param name="entity">The result.</param>
    public SetTodoStatusResponse(TodoResponse entity)
    {
        IsSuccessful = true;
        Entity = entity;
    }

    /// <summary>Initializes a new instance of the <see cref="SetTodoStatusResponse" /> class for a failure.</summary>
    /// <param name="errorDetail">Why it failed.</param>
    public SetTodoStatusResponse(ErrorDetail errorDetail)
    {
        IsSuccessful = false;
        ErrorDetail = errorDetail;
    }

    /// <summary>Gets the result; set only on success.</summary>
    [JsonPropertyName("entity")]
    public TodoResponse? Entity { get; set; }
}
