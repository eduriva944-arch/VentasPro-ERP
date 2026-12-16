using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class MovimientoStock
{
    public int Id { get; set; }
    public int InsumoId { get; set; }
    public int UsuarioId { get; set; }
    public int? PedidoId { get; set; }
    public string TipoMovimiento { get; set; } = null!;
    public decimal Cantidad { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaHora { get; set; }
    public virtual Insumo Insumo { get; set; } = null!;
    public virtual Pedido? Pedido { get; set; }
    public virtual Usuario Usuario { get; set; } = null!;
}
public class MovimientoStockDto
{
    public int Id { get; set; }
    public int InsumoId { get; set; }
    public string InsumoNombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public int? PedidoId { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaHora { get; set; }
}
