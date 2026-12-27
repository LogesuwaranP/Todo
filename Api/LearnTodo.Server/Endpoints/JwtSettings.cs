using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace LearnTodo.Server.Endpoints;

public static class JwtSettings
{
    public const string Issuer = "LearnTodo";
    public const string Audience = "LearnTodo";

    // A new random key on every start, so no secret is stored in the repo.
    // Restarting the app signs everyone out.
    public static readonly SymmetricSecurityKey SigningKey = new(RandomNumberGenerator.GetBytes(32));
}
