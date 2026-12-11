using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Features.Api.Pagamentos.DTOs.Update
{
    public class PagamentoUpdateDTO
    {
        public StatusPagamento Status { get; set; }
    }
}
