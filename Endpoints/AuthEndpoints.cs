using ApiProject.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ApiProject.Endpoints
{
    /// <summary>
    /// DTO pour les requêtes d'authentification.
    /// </summary>
    public record AuthRequest(string Username, string Password);

    /// <summary>
    /// Contient les endpoints relatifs à l'authentification.
    /// </summary>
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/auth");

            // Endpoint pour enregistrer un nouvel utilisateur (par défaut, avec le rôle "User")
            group.MapPost("/register", async (AuthService authService, AuthRequest request) =>
            {
                var user = await authService.RegisterAsync(request.Username, request.Password, "User");
                if (user == null)
                {
                    return Results.Conflict("Ce nom d'utilisateur est déjà pris.");
                }
                return Results.Ok(new { UserId = user.Id, user.Username });
            })
            .AllowAnonymous() // Tout le monde peut s'enregistrer
            .Produces<Ok<object>>()
            .Produces<Conflict<string>>()
            .WithTags("Auth");

            // Endpoint pour connecter un utilisateur et obtenir un token JWT
            group.MapPost("/login", async (AuthService authService, AuthRequest request) =>
            {
                var token = await authService.LoginAsync(request.Username, request.Password);
                if (token == null)
                {
                    return Results.Unauthorized();
                }
                return Results.Ok(new { Token = token });
            })
            .AllowAnonymous()
            .Produces<Ok<object>>()
            .Produces<UnauthorizedHttpResult>()
            .WithTags("Auth");
        }
    }
}