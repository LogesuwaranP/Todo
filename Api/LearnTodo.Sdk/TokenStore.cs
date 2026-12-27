namespace LearnTodo.Sdk;

/// <summary>
///     Holds the JWT of the signed-in user. Registered as scoped, so in Blazor Server each browser tab has its own.
/// </summary>
public class TokenStore
{
    /// <summary>The current JWT, or <c>null</c> when signed out.</summary>
    public string? Token { get; set; }
}
