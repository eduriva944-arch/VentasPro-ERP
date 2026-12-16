using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RolId { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Caja> CajaUsuarioAperturas { get; set; } = new List<Caja>();

    public virtual ICollection<Caja> CajaUsuarioCierres { get; set; } = new List<Caja>();

    public virtual ICollection<LogAuditorium> LogAuditoria { get; set; } = new List<LogAuditorium>();

    public virtual ICollection<MovimientoStock> MovimientoStocks { get; set; } = new List<MovimientoStock>();

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public virtual Rol Rol { get; set; } = null!;
}
