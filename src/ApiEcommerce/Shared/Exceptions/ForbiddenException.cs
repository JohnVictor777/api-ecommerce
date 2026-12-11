namespace ApiEcommerce.Shared.Exceptions
{
    /// <summary>
    /// Exceção de domínio lançada quando o usuário autenticado não possui permissão para acessar ou alterar o recurso.
    /// </summary>
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message)
        {
        }
    }
}
