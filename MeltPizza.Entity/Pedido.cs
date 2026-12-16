using System;
using System.Collections.Generic;

namespace MeltPizza.Entity;

public partial class Pedido
{
    public int Id { get; set; }

    public string NumeroComanda { get; set; } = null!;
    public DateTime FechaHoraIngreso { get; set; }
    public DateTime? FechaHoraListo { get; set; }
    public DateTime? FechaHoraEntrega { get; set; }
    public string Canal { get; set; } = null!;
    public string Modalidad { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public string? DireccionEntrega { get; set; }
    public decimal Total { get; set; }
    public int? ClienteId { get; set; }
    public int UsuarioRegistroId { get; set; }
    public int? PlataformaId { get; set; }
    public virtual Cliente? Cliente { get; set; }
    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();
    public virtual ICollection<MovimientoStock> MovimientoStocks { get; set; } = new List<MovimientoStock>();
    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public virtual Plataforma? Plataforma { get; set; }
    public virtual Usuario UsuarioRegistro { get; set; } = null!;
}

public class CrearDetallePedidoDto
{
    public int ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public string? Observaciones { get; set; }
}

public class CrearPedidoDto
{
    public string Canal { get; set; } = "Mostrador"; // Ej: Mostrador, Telefono, WhatsApp, App
    public string Modalidad { get; set; } = "Retiro"; // Ej: Salon, Retiro, Delivery
    public string? DireccionEntrega { get; set; }
    public int? ClienteId { get; set; }
    public int UsuarioRegistroId { get; set; }
    public int? PlataformaId { get; set; }
    public List<CrearDetallePedidoDto> Items { get; set; } = new();
}

public class DetallePedidoResponseDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public string? Observaciones { get; set; }
}

public class PedidoResponseDto
{
    public int Id { get; set; }
    public string NumeroComanda { get; set; } = string.Empty;
    public DateTime FechaHoraIngreso { get; set; }
    public DateTime? FechaHoraListo { get; set; }
    public DateTime? FechaHoraEntrega { get; set; }
    public string Canal { get; set; } = string.Empty;
    public string Modalidad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? DireccionEntrega { get; set; }
    public decimal Total { get; set; }
    public int? ClienteId { get; set; }
    public string? ClienteNombre { get; set; }
    public int UsuarioRegistroId { get; set; }
    public string UsuarioRegistroNombre { get; set; } = string.Empty;
    public int? PlataformaId { get; set; }
    public List<DetallePedidoResponseDto> Items { get; set; } = new();
}