namespace LearnTodo.Sdk.Models.Auth;

/// <summary>The credentials of a sign-in.</summary>
[DebuggerDisplay("{UserName}")]
public class LoginRequest
{
    /// <summary>Gets the user name.</summary>
    [Required]
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = null!;

    /// <summary>Gets the password.</summary>
    [Required]
    [JsonPropertyName("password")]
    public string Password { get; set; } = null!;
}
