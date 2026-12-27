namespace LearnTodo.Sdk.Models;

/// <summary>One part of a request that an <see cref="ErrorDetail" /> concerns.</summary>
[DebuggerDisplay("Target: {Target}, Message: {Message}")]
public class ErrorDetailItem
{
    /// <summary>Gets what the item is about, for example a field name.</summary>
    [Required]
    [JsonPropertyName("target")]
    public string Target { get; set; } = null!;

    /// <summary>Gets the message that describes the item.</summary>
    [Required]
    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;
}
