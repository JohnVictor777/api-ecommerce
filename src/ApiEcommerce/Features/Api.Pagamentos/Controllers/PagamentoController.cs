using ApiEcommerce.Features.Api.Pagamentos.DTOs.Create;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Response;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Update;
using ApiEcommerce.Features.Api.Pagamentos.Services;
using ApiEcommerce.Shared;
using ApiEcommerce.Shared.Extensions;
using ApiEcommerce.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiEcommerce.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoService _service;

        public PagamentoController(IPagamentoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<PagamentoResponseDTO>>> Get(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            Guid? filtroUsuario = User.IsAdmin() ? null : User.GetRequiredUserId();
            var pagamentos = await _service.GetAll(filtroUsuario, page, pageSize);
            return Ok(pagamentos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PagamentoResponseDTO>> GetById(Guid id)
        {
            var pagamento = await _service.GetById(id, User.GetRequiredUserId(), User.IsAdmin());
            if (pagamento == null)
                return NotFound();

            return Ok(pagamento);
        }

        [HttpPost]
        public async Task<ActionResult<PagamentoResponseDTO>> Create([FromBody] PagamentoCreateDTO dto)
        {
            var created = await _service.Create(User.GetRequiredUserId(), User.IsAdmin(), dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PagamentoUpdateDTO dto)
        {
            var updated = await _service.Update(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
