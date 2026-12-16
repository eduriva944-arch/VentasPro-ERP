namespace MeltPizza.Entity;

public class CrearInsumoDto
{
    public string Nombre { get; set; } = null!;
    public string UnidadMedida { get; set; } = null!;
    public decimal StockInicial { get; set; }
    public decimal PuntoPedido { get; set; }
    public int? UsuarioId { get; set; }
}

public class EditarInsumoDto
{
    public string Nombre { get; set; } = null!;
    public string UnidadMedida { get; set; } = null!;
    public decimal PuntoPedido { get; set; }
    public bool? Activo { get; set; }
}

public class InsumoResponseDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string UnidadMedida { get; set; } = null!;
    public decimal StockActual { get; set; }
    public decimal PuntoPedido { get; set; }
    public bool Activo { get; set; }
}