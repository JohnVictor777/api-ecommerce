using System.Net;
using System.Text.Json;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ApiEcommerce.Tests.Shared
{
    public class ErrorHandlingMiddlewareTests
    {
        [Theory]
        [MemberData(nameof(ExceptionCases))]
        public async Task InvokeAsync_DeveMapearExcecaoParaStatusCodeEsperado(Exception exception, HttpStatusCode expectedStatus)
        {
            var middleware = new ErrorHandlingMiddleware(
                _ => throw exception,
                NullLogger<ErrorHandlingMiddleware>.Instance);

            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            await middleware.InvokeAsync(context);

            Assert.Equal((int)expectedStatus, context.Response.StatusCode);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var doc = await JsonDocument.ParseAsync(context.Response.Body);
            Assert.True(doc.RootElement.TryGetProperty("message", out _));
            Assert.True(doc.RootElement.TryGetProperty("detail", out _));
        }

        public static IEnumerable<object[]> ExceptionCases()
        {
            yield return [new NotFoundException("Não encontrado"), HttpStatusCode.NotFound];
            yield return [new ValidationException("Inválido"), HttpStatusCode.BadRequest];
            yield return [new ForbiddenException("Sem permissão"), HttpStatusCode.Forbidden];
            yield return [new UnauthorizedAccessException("Não autenticado"), HttpStatusCode.Unauthorized];
            yield return [new DbUpdateConcurrencyException("Concorrência"), HttpStatusCode.Conflict];
            yield return [new DbUpdateException("Restrição"), HttpStatusCode.Conflict];
            yield return [new InvalidOperationException("Erro interno"), HttpStatusCode.InternalServerError];
        }
    }
}
