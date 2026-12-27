namespace LearnTodo.Sdk.Models;

/// <summary>Why an operation failed in an expected way: a code to act on, a message to show, and what it concerns.</summary>
[DebuggerDisplay("Code: {Code}, Message: {Message}, Items: {Items.Count}")]
public class ErrorDetail
{
    /// <summary>Gets the failure code, one of <see cref="ErrorCodes" />.</summary>
    [Required]
    [JsonPropertyName("code")]
    public string Code { get; set; } = null!;

    /// <summary>Gets the message that describes the failure.</summary>
    [Required]
    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;

    /// <summary>Gets the parts the failure concerns, for example the fields that are wrong; empty when it concerns the whole request.</summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<ErrorDetailItem> Items { get; set; } = [];
}
