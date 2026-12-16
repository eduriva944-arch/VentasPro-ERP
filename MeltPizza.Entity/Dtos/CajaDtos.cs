namespace MeltPizza.Entity;

public class AbrirCajaDto
{
    public int UsuarioAperturaId { get; set; }
    public decimal MontoInicial { get; set; }
}

public class CerrarCajaDto
{
    public int UsuarioCierreId { get; set; }
    public decimal MontoFinalDeclarado { get; set; }
}

public class CajaResponseDto
{
    public int Id { get; set; }
    public int UsuarioAperturaId { get; set; }
    public string UsuarioAperturaNombre { get; set; } = string.Empty;
    public int? UsuarioCierreId { get; set; }
    public string? UsuarioCierreNombre { get; set; }
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal TotalPagosAprobados { get; set; }
    public decimal SaldoEsperado { get; set; }
    public decimal? MontoFinal { get; set; }
    public decimal? Diferencia { get; set; }
    public string Estado { get; set; } = string.Empty;
    public List<PagoResponseDto> Pagos { get; set; } = new();
}