namespace LearnTodo.Sdk.Models;

/// <summary>
///     The shared part of a response to an operation that can fail in an expected way. The failure travels in the body, so
///     the caller checks <see cref="IsSuccessful" /> and never catches an exception for it.
/// </summary>
[DebuggerDisplay("IsSuccessful: {IsSuccessful}, ErrorDetail: {ErrorDetail}")]
public abstract class ApiResponseBase
{
    /// <summary>Gets a value indicating whether the operation succeeded. When it did not, <see cref="ErrorDetail" /> says why.</summary>
    [MemberNotNullWhen(false, nameof(ErrorDetail))]
    [JsonPropertyName("isSuccessful")]
    public bool IsSuccessful { get; set; }

    /// <summary>Gets why the operation failed; <c>null</c> when it succeeded.</summary>
    [JsonPropertyName("errorDetail")]
    public ErrorDetail? ErrorDetail { get; set; }
}
