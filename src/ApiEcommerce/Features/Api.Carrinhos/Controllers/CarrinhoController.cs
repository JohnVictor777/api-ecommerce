using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.DTOs.Update;
using ApiEcommerce.Features.Api.Carrinhos.Services;
using ApiEcommerce.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiEcommerce.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CarrinhoController : ControllerBase
    {
        private readonly ICarrinhoService _service;

        public CarrinhoController(ICarrinhoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            Guid? filtroUsuario = User.IsAdmin() ? null : User.GetRequiredUserId();
            var carrinhos = await _service.GetAll(filtroUsuario, page, pageSize);
            return Ok(carrinhos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var carrinho = await _service.GetById(id, User.GetRequiredUserId(), User.IsAdmin());
            return Ok(carrinho);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CarrinhoCreateDTO dto)
        {
            var criado = await _service.Create(User.GetRequiredUserId(), dto);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] CarrinhoUpdateDTO dto)
        {
            await _service.Update(id, User.GetRequiredUserId(), User.IsAdmin(), dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.Delete(id, User.GetRequiredUserId(), User.IsAdmin());
            return NoContent();
        }
    }
}
