namespace LearnTodo.Sdk.Models.Auth;

using LearnTodo.Sdk.Models;

/// <summary>The outcome of <c>Login</c>: the token on success, or why it failed.</summary>
[DebuggerDisplay("IsSuccessful: {IsSuccessful}")]
public class LoginResponse : ApiResponseBase
{
    /// <summary>Initializes a new instance of the <see cref="LoginResponse" /> class for deserialization.</summary>
    [JsonConstructor]
    public LoginResponse()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="LoginResponse" /> class for a success.</summary>
    /// <param name="entity">The result.</param>
    public LoginResponse(string entity)
    {
        IsSuccessful = true;
        Entity = entity;
    }

    /// <summary>Initializes a new instance of the <see cref="LoginResponse" /> class for a failure.</summary>
    /// <param name="errorDetail">Why it failed.</param>
    public LoginResponse(ErrorDetail errorDetail)
    {
        IsSuccessful = false;
        ErrorDetail = errorDetail;
    }

    /// <summary>Gets the result; set only on success.</summary>
    [JsonPropertyName("entity")]
    public string? Entity { get; set; }
}
