using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Shared;
using ApiEcommerce.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiEcommerce.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _service;

        public PedidoController(IPedidoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            Guid? filtroUsuario = User.IsAdmin() ? null : User.GetRequiredUserId();
            var pedidos = await _service.GetAll(filtroUsuario, page, pageSize);
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var pedido = await _service.GetById(id, User.GetRequiredUserId(), User.IsAdmin());
            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PedidoCreateDTO dto)
        {
            var criado = await _service.Create(User.GetRequiredUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var criado = await _service.CheckoutFromCarrinho(User.GetRequiredUserId());
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }

        [HttpPost("{id}/cancelar")]
        public async Task<IActionResult> Cancelar(Guid id)
        {
            await _service.Cancelar(id, User.GetRequiredUserId(), User.IsAdmin());
            return NoContent();
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PedidoUpdateDTO dto)
        {
            await _service.Update(id, dto);
            return NoContent();
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.Delete(id);
            return NoContent();
        }
    }
}
