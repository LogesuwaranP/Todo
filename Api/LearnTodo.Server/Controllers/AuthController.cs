namespace LearnTodo.Server.Controllers;

using System.Security.Claims;
using LearnTodo.Sdk.Models;
using LearnTodo.Sdk.Models.Auth;
using LearnTodo.Sdk.Routes;
using LearnTodo.Server.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

/// <summary>Signs users in.</summary>
[ApiController]
[Route(AuthRoutes.Base)]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    [HttpPost(AuthRoutes.LoginSegment)]
    public LoginResponse Login([FromBody] LoginRequest request)
    {
        // Demo user only. A real app checks a user store with hashed passwords.
        if (request is not { UserName: "admin", Password: "password" })
        {
            return new LoginResponse(new ErrorDetail { Code = ErrorCodes.InvalidCredentials, Message = "Wrong user name or password." });
        }

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.Issuer,
            Audience = JwtSettings.Audience,
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, request.UserName)]),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(JwtSettings.SigningKey, SecurityAlgorithms.HmacSha256)
        });

        return new LoginResponse(token);
    }
}
