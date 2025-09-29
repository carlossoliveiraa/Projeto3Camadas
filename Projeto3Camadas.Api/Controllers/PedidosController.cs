using Microsoft.AspNetCore.Mvc;
using Projeto3Camadas.Application.Contracts;
using Projeto3Camadas.Application.Dtos;
using Projeto3Camadas.Application.Outputs;

namespace Projeto3Camadas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _service;

        public PedidosController(IPedidoService service) => _service = service;

        /// <summary>Criar um novo pedido com seus itens.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(PedidoOutput), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreatePedidoInput input, CancellationToken ct)
        {
            try
            {
                var result = await _service.CreateAsync(input, ct);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>Obter um pedido por Id (com itens).</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PedidoOutput), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);
            return result is null ? NotFound() : Ok(result);
        }
    }
}
