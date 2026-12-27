namespace LearnTodo.Services.Authentication;

// The JWT of the signed-in user. Scoped, so each browser tab (Blazor circuit) has its own.
public sealed class TokenStore
{
    public string? Token { get; set; }
}
