namespace LearnTodo.Sdk.Models.Todos;

using LearnTodo.Sdk.Models;

/// <summary>The outcome of <c>DeleteTodo</c>: the deleted todo on success, or why it failed.</summary>
[DebuggerDisplay("IsSuccessful: {IsSuccessful}")]
public class DeleteTodoResponse : ApiResponseBase
{
    /// <summary>Initializes a new instance of the <see cref="DeleteTodoResponse" /> class for deserialization.</summary>
    [JsonConstructor]
    public DeleteTodoResponse()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DeleteTodoResponse" /> class for a success.</summary>
    /// <param name="entity">The result.</param>
    public DeleteTodoResponse(TodoResponse entity)
    {
        IsSuccessful = true;
        Entity = entity;
    }

    /// <summary>Initializes a new instance of the <see cref="DeleteTodoResponse" /> class for a failure.</summary>
    /// <param name="errorDetail">Why it failed.</param>
    public DeleteTodoResponse(ErrorDetail errorDetail)
    {
        IsSuccessful = false;
        ErrorDetail = errorDetail;
    }

    /// <summary>Gets the result; set only on success.</summary>
    [JsonPropertyName("entity")]
    public TodoResponse? Entity { get; set; }
}
