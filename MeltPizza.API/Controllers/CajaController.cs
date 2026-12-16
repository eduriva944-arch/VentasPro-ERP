using MeltPizza.BLL.Services;
using MeltPizza.Entity;
using Microsoft.AspNetCore.Mvc;

namespace MeltPizza.API.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class CajaController : ControllerBase
{
    private readonly CajaService _cajaService;

    public CajaController(CajaService cajaService)
    {
        _cajaService = cajaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CajaResponseDto>>> ObtenerTodas()
    {
        var cajas = await _cajaService.ObtenerTodasAsync();
        return Ok(cajas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CajaResponseDto>> ObtenerPorId(int id)
    {
        try
        {
            var caja = await _cajaService.ObtenerPorIdAsync(id);
            return Ok(caja);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("abierta")]
    public async Task<IActionResult> ObtenerAbierta()
    {
        var caja = await _cajaService.ObtenerCajaAbiertaAsync();
        if (caja == null)
            return NotFound(new { mensaje = "No hay ninguna caja abierta." });

        return Ok(caja);
    }
    

    [HttpPost("abrir")]
    public async Task<ActionResult<CajaResponseDto>> AbrirCaja([FromBody] AbrirCajaDto dto)
    {
        try
        {
            var caja = await _cajaService.AbrirCajaAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = caja.Id }, caja);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/cerrar")]
    public async Task<ActionResult<CajaResponseDto>> CerrarCaja(int id, [FromBody] CerrarCajaDto dto)
    {
        try
        {
            var caja = await _cajaService.CerrarCajaAsync(id, dto);
            return Ok(caja);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            return BadRequest(ex.Message);
        }
    }
}

