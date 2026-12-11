using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Usuarios.DTOs.Update;
using ApiEcommerce.Features.Api.Usuarios.Services;
using ApiEcommerce.Shared;
using ApiEcommerce.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ApiEcommerce.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var usuarios = await _service.GetAll(page, pageSize);
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            if (!User.CanAccessUser(id))
                return Forbid();

            var usuario = await _service.GetById(id);
            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        [HttpPost]
        public async Task<IActionResult> Create(UsuarioCreateDTO dto)
        {
            var usuario = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, usuario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UsuarioUpdateDTO dto)
        {
            if (!User.CanAccessUser(id))
                return Forbid();

            await _service.Update(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!User.CanAccessUser(id))
                return Forbid();

            await _service.Delete(id);
            return NoContent();
        }
    }
}
