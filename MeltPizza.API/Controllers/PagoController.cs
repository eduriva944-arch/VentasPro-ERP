using MeltPizza.BLL.Services;
using MeltPizza.Entity;
using Microsoft.AspNetCore.Mvc;

namespace MeltPizza.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagoController : ControllerBase
{
    private readonly PagoService _pagoService;

    public PagoController(PagoService pagoService)
    {
        _pagoService = pagoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PagoResponseDto>>> GetTodos()
    {
        var pagos = await _pagoService.ObtenerTodosAsync();
        return Ok(pagos);
    }

    [HttpGet("pedido/{pedidoId:int}")]
    public async Task<ActionResult<List<PagoResponseDto>>> GetPorPedido(int pedidoId)
    {
        var pagos = await _pagoService.ObtenerPorPedidoAsync(pedidoId);
        return Ok(pagos);
    }

    [HttpGet("caja/{cajaId:int}")]
    public async Task<ActionResult<List<PagoResponseDto>>> GetPorCaja(int cajaId)
    {
        var pagos = await _pagoService.ObtenerPorCajaAsync(cajaId);
        return Ok(pagos);
    }

    [HttpPost]
    public async Task<ActionResult<PagoResponseDto>> RegistrarPago([FromBody] RegistrarPagoDto dto)
    {
        try
        {
            var pago = await _pagoService.RegistrarPagoAsync(dto);
            return Ok(pago);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}