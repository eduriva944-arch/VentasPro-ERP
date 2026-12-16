using MeltPizza.BLL.Services;
using MeltPizza.Entity;
using Microsoft.AspNetCore.Mvc;

namespace MeltPizza.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InsumoController : ControllerBase
{
    private readonly InsumoService _insumoService;

    public InsumoController(InsumoService insumoService)
    {
        _insumoService = insumoService;
    }

    // GET: api/Insumo?incluirInactivos=false
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos([FromQuery] bool incluirInactivos = false)
    {
        var insumos = await _insumoService.ListarInsumosAsync(incluirInactivos);
        return Ok(insumos);
    }

    // GET: api/Insumo/bajo-stock (Alerta de reposición según PuntoPedido)
    [HttpGet("bajo-stock")]
    public async Task<IActionResult> ObtenerBajoStock()
    {
        var alertas = await _insumoService.ListarBajoStockAsync();
        return Ok(alertas);
    }

    // GET: api/Insumo/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var insumo = await _insumoService.ObtenerPorIdAsync(id);
        if (insumo == null)
            return NotFound(new { mensaje = $"Insumo {id} no encontrado." });

        return Ok(insumo);
    }

    // POST: api/Insumo
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearInsumoDto dto)
    {
        try
        {
            var creado = await _insumoService.RegistrarInsumoAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/Insumo/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, [FromBody] EditarInsumoDto dto)
    {
        try
        {
            var actualizado = await _insumoService.EditarInsumoAsync(id, dto);
            return Ok(actualizado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPatch("{id:int}/stock")]
    public async Task<IActionResult> AjustarStock(
        int id,
        [FromQuery] decimal variacion,
        [FromQuery] int usuarioId,
        [FromQuery] string? motivo = null)
    {
        try
        {
            var actualizado = await _insumoService.AjustarStockAsync(id, variacion, usuarioId, motivo);
            return Ok(actualizado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // GET: api/Insumo/1/movimientos
    [HttpGet("{id:int}/movimientos")]
    public async Task<IActionResult> ObtenerMovimientos(int id)
    {
        var movimientos = await _insumoService.ListarMovimientosPorInsumoAsync(id);
        return Ok(movimientos);
    }

    // DELETE: api/Insumo/1 (Baja lógica)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _insumoService.EliminarLogicoAsync(id);
        if (!eliminado)
            return NotFound(new { mensaje = $"Insumo {id} no encontrado." });

        return Ok(new { mensaje = $"Insumo {id} dado de baja correctamente." });
    }

    // PATCH: api/Insumo/1/activar
    [HttpPatch("{id:int}/activar")]
    public async Task<IActionResult> Reactivar(int id)
    {
        var reactivado = await _insumoService.ReactivarAsync(id);
        if (!reactivado)
            return NotFound(new { mensaje = $"Insumo {id} no encontrado." });

        return Ok(new { mensaje = $"Insumo {id} reactivado correctamente." });
    }

    // PATCH: api/Insumo/1/desactivar
    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar(int id)
    {
        await _insumoService.DesactivarAsync(id);
        return Ok(new { mensaje = $"Insumo {id} desactivado correctamente." });
    }
    }