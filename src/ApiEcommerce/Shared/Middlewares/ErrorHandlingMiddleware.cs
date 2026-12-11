using System.Net;
using ApiEcommerce.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Shared.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _nextDelegate;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _nextDelegate = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _nextDelegate(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exceção não tratada em {Path}", context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var statusCode = HttpStatusCode.InternalServerError;
            var message = "Erro interno no servidor";
            var detail = "Ocorreu um erro inesperado.";

            switch (exception)
            {
                case NotFoundException notFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = notFoundException.Message;
                    detail = notFoundException.Message;
                    break;
                case ValidationException validationException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = validationException.Message;
                    detail = validationException.Message;
                    break;
                case ForbiddenException forbiddenException:
                    statusCode = HttpStatusCode.Forbidden;
                    message = forbiddenException.Message;
                    detail = forbiddenException.Message;
                    break;
                case UnauthorizedAccessException unauthorizedException:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = unauthorizedException.Message;
                    detail = unauthorizedException.Message;
                    break;
                case DbUpdateConcurrencyException:
                    statusCode = HttpStatusCode.Conflict;
                    message = "Conflito de dados";
                    detail = "O registro que você tentou atualizar foi modificado ou excluído por outro usuário. Por favor, tente novamente.";
                    break;
                case DbUpdateException:
                    statusCode = HttpStatusCode.Conflict;
                    message = "Conflito ao persistir dados";
                    detail = "Não foi possível concluir a operação devido a uma restrição de integridade dos dados.";
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                message,
                detail
            };

            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
