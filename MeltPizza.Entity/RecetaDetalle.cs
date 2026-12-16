using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class RecetaDetalle
{
    public int ProductoId { get; set; }
    public int InsumoId { get; set; }
    public decimal CantidadRequerida { get; set; }
    public virtual Insumo Insumo { get; set; } = null!;
    public virtual Producto Producto { get; set; } = null!;
}
public class RecetaDetalleDto
{
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public int InsumoId { get; set; }
    public string InsumoNombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal CantidadRequerida { get; set; }
}