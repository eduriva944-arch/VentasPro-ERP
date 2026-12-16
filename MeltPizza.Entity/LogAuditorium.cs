using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class LogAuditorium
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Entidad { get; set; } = null!;

    public int EntidadId { get; set; }

    public string Accion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
