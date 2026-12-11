namespace ApiEcommerce.Shared.Models
{
    /// <summary>
    /// Estrutura padronizada para respostas paginadas da API.
    /// </summary>
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

        public static (int Page, int PageSize) Normalize(int page, int pageSize, int maxPageSize = 100)
        {
            var normalizedPage = page < 1 ? 1 : page;
            var normalizedSize = Math.Clamp(pageSize < 1 ? 20 : pageSize, 1, maxPageSize);
            return (normalizedPage, normalizedSize);
        }
    }
}
