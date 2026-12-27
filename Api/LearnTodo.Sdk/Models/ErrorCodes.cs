namespace LearnTodo.Sdk.Models;

/// <summary>The codes of <see cref="ErrorDetail.Code" />.</summary>
public static class ErrorCodes
{
    /// <summary>The todo the request names does not exist.</summary>
    public const string NotFound = "notFound";

    /// <summary>The user name or password is wrong.</summary>
    public const string InvalidCredentials = "invalidCredentials";
}
