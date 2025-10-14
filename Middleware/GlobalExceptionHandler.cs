using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace ApiProject.Middleware
{
    /// <summary>
    /// Middleware personnalisé pour intercepter les exceptions globales et retourner une réponse JSON standard.
    /// </summary>
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Une erreur inattendue est survenue: {Message}", exception.Message);

            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            httpContext.Response.ContentType = "application/json";

            var errorResponse = new
            {
                Title = "Une erreur interne est survenue.",
                Status = httpContext.Response.StatusCode,
                Detail = "Une erreur inattendue a empêché le traitement de votre requête. Veuillez réessayer plus tard."
            };

            await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);

            return true; // Indique que l'exception a été gérée.
        }
    }
}