namespace MeltPizza.Entity;

public class RegistrarPagoDto
{
    public int PedidoId { get; set; }
    public decimal Importe { get; set; }
    public string MedioPago { get; set; } = string.Empty; // Efectivo, Transferencia, Debito, Credito, MercadoPago
}

public class PagoResponseDto
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public string NumeroComanda { get; set; } = string.Empty;
    public int CajaId { get; set; }
    public decimal Importe { get; set; }
    public string MedioPago { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
}