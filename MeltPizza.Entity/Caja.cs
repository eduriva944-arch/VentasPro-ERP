using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class Caja
{
    public int Id { get; set; }
    public int UsuarioAperturaId { get; set; }
    public int? UsuarioCierreId { get; set; }
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal? MontoFinal { get; set; }
    public string Estado { get; set; } = null!;
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public virtual Usuario UsuarioApertura { get; set; } = null!;
    public virtual Usuario? UsuarioCierre { get; set; }
}
