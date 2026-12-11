using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiEcommerce.Shared.Extensions
{
    /// <summary>
    /// Métodos auxiliares para extrair identidade e permissões do usuário autenticado a partir das claims do JWT.
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        public static Guid? GetUserId(this ClaimsPrincipal user)
        {
            var rawId = user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);

            return Guid.TryParse(rawId, out var userId) ? userId : null;
        }

        public static Guid GetRequiredUserId(this ClaimsPrincipal user)
        {
            return user.GetUserId()
                ?? throw new UnauthorizedAccessException("Identificador do usuário ausente ou inválido no token.");
        }

        public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(Roles.Admin);

        public static bool CanAccessUser(this ClaimsPrincipal user, Guid targetUserId)
        {
            return user.IsAdmin() || user.GetUserId() == targetUserId;
        }
    }
}
