using Microsoft.AspNetCore.Mvc;
using MeltPizza.BLL.Services;
using MeltPizza.Entity;

namespace MeltPizza.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductoController : ControllerBase
{
    private readonly ProductoService _productoService;

    public ProductoController(ProductoService productoService)
    {
        _productoService = productoService;
    }

    // GET: api/Producto?incluirInactivos=false
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos([FromQuery] bool incluirInactivos = false)
    {
        var productos = await _productoService.ListarProductosAsync(incluirInactivos);
        return Ok(productos);
    }

    // GET: api/Producto/4
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id);
        if (producto == null)
            return NotFound(new { mensaje = $"Producto {id} no encontrado." });

        return Ok(producto);
    }

    // POST: api/Producto
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearProductoDto dto)
    {
        try
        {
            var creado = await _productoService.RegistrarProductoAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/Producto/4
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, [FromBody] EditarProductoDto dto)
    {
        try
        {
            var actualizado = await _productoService.EditarProductoAsync(id, dto);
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

    // DELETE: api/Producto/4 (Baja lógica)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _productoService.EliminarLogicoAsync(id);
        if (!eliminado)
            return NotFound(new { mensaje = $"Producto {id} no encontrado." });

        return Ok(new { mensaje = $"Producto {id} dado de baja correctamente." });
    }

    // PATCH: api/Producto/4/activar
    [HttpPatch("{id:int}/activar")]
    public async Task<IActionResult> Reactivar(int id)
    {
        var reactivado = await _productoService.ReactivarAsync(id);
        if (!reactivado)
            return NotFound(new { mensaje = $"Producto {id} no encontrado." });

        return Ok(new { mensaje = $"Producto {id} reactivado correctamente." });
    }
}