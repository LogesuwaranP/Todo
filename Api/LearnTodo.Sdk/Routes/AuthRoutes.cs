namespace LearnTodo.Sdk.Routes;

/// <summary>
///     Routes of the sign-in endpoints, shared by the API controllers and the SDK client.
/// </summary>
public static class AuthRoutes
{
    /// <summary>The base route of the sign-in endpoints.</summary>
    public const string Base = "auth";

    /// <summary>The segment, below <see cref="Base" />, that signs a user in.</summary>
    public const string LoginSegment = "login";

    /// <summary>The full route that signs a user in.</summary>
    public const string Login = $"{Base}/{LoginSegment}";
}
