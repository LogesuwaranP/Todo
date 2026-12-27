namespace LearnTodo.Server.Configuration;

using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

internal static class JwtSettings
{
    public const string Issuer = "LearnTodo";
    public const string Audience = "LearnTodo";

    // A new random key on every start, so no secret is stored in the repo.
    // Restarting the API signs everyone out.
    public static readonly SymmetricSecurityKey SigningKey = new(RandomNumberGenerator.GetBytes(32));
}
