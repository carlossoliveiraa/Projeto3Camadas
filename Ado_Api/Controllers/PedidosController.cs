using Ado_Api.Aplicacacao.Services;
using Ado_Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ado_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _service;
        public PedidosController(PedidoService service) => _service = service;

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Pedido pedido, CancellationToken ct)
        {
            try
            {
                var id = await _service.CriarAsync(pedido, ct);
                var created = await _service.ObterAsync(id, ct);
                return CreatedAtAction(nameof(GetById), new { id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // READ (paged)
        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
            => Ok(await _service.ListarAsync(page, pageSize, ct));

        // READ by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
        {
            var result = await _service.ObterAsync(id, ct);
            return result is null ? NotFound() : Ok(result);
        }

        // UPDATE (substitui itens)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Pedido pedido, CancellationToken ct)
        {
            if (id != pedido.Id) return BadRequest(new { error = "Id do recurso difere do corpo." });
            try
            {
                var ok = await _service.AtualizarAsync(pedido, ct);
                return ok ? NoContent() : NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var ok = await _service.ExcluirAsync(id, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}
