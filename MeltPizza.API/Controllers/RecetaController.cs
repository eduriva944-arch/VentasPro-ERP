using MeltPizza.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeltPizza.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RecetaController : ControllerBase
{
    private readonly RecetaService _recetaService;

    public RecetaController(RecetaService recetaService)
    {
        _recetaService = recetaService;
    }

    // GET: api/Receta/producto/1
    [HttpGet("producto/{productoId:int}")]
    public async Task<IActionResult> ObtenerPorProducto(int productoId)
    {
        var receta = await _recetaService.ListarRecetaDeProductoAsync(productoId);
        return Ok(receta);
    }

    // POST: api/Receta?productoId=1&insumoId=1&cantidadRequerida=0.30
    [HttpPost]
    public async Task<IActionResult> GuardarIngrediente(
        [FromQuery] int productoId,
        [FromQuery] int insumoId,
        [FromQuery] decimal cantidadRequerida)
    {
        try
        {
            var resultado = await _recetaService.AgregarOActualizarIngredienteAsync(productoId, insumoId, cantidadRequerida);
            return Ok(resultado);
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

    // DELETE: api/Receta/producto/1/insumo/1
    [HttpDelete("producto/{productoId:int}/insumo/{insumoId:int}")]
    public async Task<IActionResult> QuitarIngrediente(int productoId, int insumoId)
    {
        var eliminado = await _recetaService.QuitarIngredienteAsync(productoId, insumoId);
        if (!eliminado)
            return NotFound(new { mensaje = $"El insumo {insumoId} no forma parte de la receta del producto {productoId}." });

        return Ok(new { mensaje = "Ingrediente quitado de la receta correctamente." });
    }
}
