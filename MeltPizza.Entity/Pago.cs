using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class Pago
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int CajaId { get; set; }

    public decimal Importe { get; set; }

    public string MedioPago { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateTime FechaHora { get; set; }

    public virtual Caja Caja { get; set; } = null!;

    public virtual Pedido Pedido { get; set; } = null!;
}
