using System.Security.Claims;
using LearnTodo.Sdk.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LearnTodo.Server.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", (LoginRequest request) =>
        {
            // Demo user only. A real app checks a user store with hashed passwords.
            if (request is not { UserName: "admin", Password: "password" })
            {
                return Results.Unauthorized();
            }

            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = JwtSettings.Issuer,
                Audience = JwtSettings.Audience,
                Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, request.UserName)]),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(JwtSettings.SigningKey, SecurityAlgorithms.HmacSha256)
            });

            return Results.Ok(new LoginResponse(token));
        });
    }
}
