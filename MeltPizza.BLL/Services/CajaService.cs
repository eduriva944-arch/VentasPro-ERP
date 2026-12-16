using MeltPizza.DAL.Repositories;
using MeltPizza.Entity;

namespace MeltPizza.BLL.Services;

public class CajaService
{
    private readonly CajaRepository _cajaRepository;

    public CajaService(CajaRepository cajaRepository)
    {
        _cajaRepository = cajaRepository;
    }

    public async Task<List<CajaResponseDto>> ObtenerTodasAsync()
    {
        var cajas = await _cajaRepository.ObtenerTodasAsync();
        return cajas.Select(MapearADto).ToList();
    }

    public async Task<CajaResponseDto> ObtenerPorIdAsync(int id)
    {
        var caja = await _cajaRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"No se encontró la caja con ID {id}.");

        return MapearADto(caja);
    }

    public async Task<CajaResponseDto?> ObtenerCajaAbiertaAsync()
    {
        var caja = await _cajaRepository.ObtenerCajaAbiertaAsync();
        return caja == null ? null : MapearADto(caja);
    }

    public async Task<CajaResponseDto> AbrirCajaAsync(AbrirCajaDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Debe enviar los datos de apertura.");

        if (dto.UsuarioAperturaId <= 0)
            throw new ArgumentException("Debe indicar un usuario válido.");

        if (dto.MontoInicial < 0)
            throw new ArgumentException("El monto inicial no puede ser negativo.");

        var cajaAbierta = await _cajaRepository.ObtenerCajaAbiertaAsync();
        if (cajaAbierta != null)
            throw new InvalidOperationException($"Ya existe una caja abierta (ID {cajaAbierta.Id}). Debe cerrarla antes de abrir una nueva.");

        var nuevaCaja = new Caja
        {
            UsuarioAperturaId = dto.UsuarioAperturaId,
            FechaApertura = DateTime.Now,
            MontoInicial = dto.MontoInicial,
            Estado = "Abierta"
        };

        var creada = await _cajaRepository.AbrirCajaAsync(nuevaCaja);
        var cajaCompleta = await _cajaRepository.ObtenerPorIdAsync(creada.Id);
        return MapearADto(cajaCompleta!);
    }

    public async Task<CajaResponseDto> CerrarCajaAsync(int id, CerrarCajaDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Debe enviar los datos del cierre.");

        if (id <= 0)
            throw new ArgumentException("El ID de la caja debe ser mayor a 0.");

        if (dto.UsuarioCierreId <= 0)
            throw new ArgumentException("Debe indicar un usuario válido.");

        if (dto.MontoFinalDeclarado < 0)
            throw new ArgumentException("El monto final declarado no puede ser negativo.");

        var caja = await _cajaRepository.ObtenerPorIdAsync(id)
            ?? throw new KeyNotFoundException($"No se encontró la caja con ID {id}.");

        if (!caja.Estado.Equals("Abierta", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"La caja ID {id} ya se encuentra cerrada.");

        caja.UsuarioCierreId = dto.UsuarioCierreId;
        caja.FechaCierre = DateTime.Now;
        caja.MontoFinal = dto.MontoFinalDeclarado;
        caja.Estado = "Cerrada";

        await _cajaRepository.ActualizarCajaAsync(caja);
        var cajaActualizada = await _cajaRepository.ObtenerPorIdAsync(id);
        return MapearADto(cajaActualizada!);
    }

    private static CajaResponseDto MapearADto(Caja caja)
    {
        var pagosDto = caja.Pagos.Select(p => new PagoResponseDto
        {
            Id = p.Id,
            PedidoId = p.PedidoId,
            NumeroComanda = p.Pedido?.NumeroComanda ?? string.Empty,
            CajaId = p.CajaId,
            Importe = p.Importe,
            MedioPago = p.MedioPago,
            Estado = p.Estado,
            FechaHora = p.FechaHora
        }).ToList();

        var totalPagosAprobados = pagosDto
            .Where(p => p.Estado == "Aprobado")
            .Sum(p => p.Importe);

        var totalEfectivo = pagosDto
            .Where(p =>
                p.Estado == "Aprobado" &&
                p.MedioPago.Equals(
                    "Efectivo",
                    StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Importe);

        var saldoEsperado = caja.MontoInicial + totalEfectivo;

        return new CajaResponseDto
        {
            Id = caja.Id,
            UsuarioAperturaId = caja.UsuarioAperturaId,
            UsuarioAperturaNombre = caja.UsuarioApertura?.Nombre ?? string.Empty,
            UsuarioCierreId = caja.UsuarioCierreId,
            UsuarioCierreNombre = caja.UsuarioCierre?.Nombre,
            FechaApertura = caja.FechaApertura,
            FechaCierre = caja.FechaCierre,
            MontoInicial = caja.MontoInicial,
            TotalPagosAprobados = totalPagosAprobados,
            SaldoEsperado = saldoEsperado,
            MontoFinal = caja.MontoFinal,
            Diferencia = caja.MontoFinal.HasValue
                ? caja.MontoFinal.Value - saldoEsperado
                : null,
            Estado = caja.Estado,
            Pagos = pagosDto
        };
    }
}