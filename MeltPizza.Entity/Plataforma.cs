using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class Plataforma
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
