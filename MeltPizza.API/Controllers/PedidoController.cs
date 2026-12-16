using MeltPizza.BLL.Services;
using MeltPizza.Entity;
using Microsoft.AspNetCore.Mvc;

namespace MeltPizza.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PedidoController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    public PedidoController(PedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    // GET: api/Pedido
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var pedidos = await _pedidoService.ListarPedidosAsync();
        return Ok(pedidos);
    }

    // GET: api/Pedido/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var pedido = await _pedidoService.ObtenerPorIdAsync(id);
            return Ok(pedido);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    // POST: api/Pedido
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
    {
        try
        {
            var pedido = await _pedidoService.CrearPedidoAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, pedido);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string nuevoEstado)
    {
        try
        {
            var pedidoActualizado = await _pedidoService.CambiarEstadoAsync(id, nuevoEstado);
            return Ok(pedidoActualizado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
