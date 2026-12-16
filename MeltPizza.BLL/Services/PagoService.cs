using MeltPizza.DAL.Repositories;
using MeltPizza.Entity;

namespace MeltPizza.BLL.Services;

public class PagoService
{
    private readonly PagoRepository _pagoRepository;
    private readonly CajaRepository _cajaRepository;
    private readonly PedidoRepository _pedidoRepository;

    private static readonly HashSet<string> MediosValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "Efectivo",
        "Transferencia",
        "Debito",
        "Credito",
        "MercadoPago"
    };

    public PagoService(
        PagoRepository pagoRepository,
        CajaRepository cajaRepository,
        PedidoRepository pedidoRepository)
    {
        _pagoRepository = pagoRepository;
        _cajaRepository = cajaRepository;
        _pedidoRepository = pedidoRepository;
    }

    public async Task<List<PagoResponseDto>> ObtenerTodosAsync()
    {
        var pagos = await _pagoRepository.ObtenerTodosAsync();
        return pagos.Select(p => MapearADto(p)).ToList();
    }

    public async Task<List<PagoResponseDto>> ObtenerPorPedidoAsync(int pedidoId)
    {
        var pagos = await _pagoRepository.ObtenerPorPedidoAsync(pedidoId);
        return pagos.Select(p => MapearADto(p)).ToList();
    }

    public async Task<List<PagoResponseDto>> ObtenerPorCajaAsync(int cajaId)
    {
        var pagos = await _pagoRepository.ObtenerPorCajaAsync(cajaId);
        return pagos.Select(p => MapearADto(p)).ToList();
    }

    public async Task<PagoResponseDto> RegistrarPagoAsync(RegistrarPagoDto dto)
    {
        if (dto == null)
            throw new ArgumentException("Debe enviar los datos del pago.");

        if (dto.PedidoId <= 0)
            throw new ArgumentException("Debe indicar un PedidoId válido.");

        if (dto.Importe <= 0)
            throw new ArgumentException("El importe del pago debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(dto.MedioPago) ||
            !MediosValidos.Contains(dto.MedioPago.Trim()))
        {
            throw new ArgumentException(
                $"Medio de pago inválido. Valores permitidos: {string.Join(", ", MediosValidos)}.");
        }

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(dto.PedidoId)
            ?? throw new KeyNotFoundException(
                $"No se encontró el pedido con ID {dto.PedidoId}.");

        if (pedido.Estado.Equals(EstadosPedido.Cancelado, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "No se puede registrar un pago para un pedido cancelado.");

        var cajaAbierta = await _cajaRepository.ObtenerCajaAbiertaAsync()
            ?? throw new InvalidOperationException(
                "No se puede registrar el pago porque no hay ninguna caja abierta.");

        // Obtener pagos anteriores del pedido
        var pagosAnteriores = await _pagoRepository.ObtenerPorPedidoAsync(dto.PedidoId);

        // Sumar solamente los pagos aprobados
        // Sumar pagos aprobados o marcados como pagados
        decimal totalPagado = pagosAnteriores
            .Where(p => p.Estado.Equals(EstadosPago.Aprobado, StringComparison.OrdinalIgnoreCase) ||
                       p.Estado.Equals(EstadosPago.Pagado, StringComparison.OrdinalIgnoreCase))
            .Sum(p => p.Importe);

        // Calcular cuánto falta pagar
        decimal saldoPendiente = pedido.Total - totalPagado;

        if (saldoPendiente <= 0)
            throw new InvalidOperationException(
                $"El pedido {pedido.NumeroComanda} ya está completamente pagado.");

        if (dto.Importe > saldoPendiente)
            throw new ArgumentException(
                $"El importe supera el saldo pendiente. Pendiente: ${saldoPendiente:N2}.");

        var medioNormalizado = MediosValidos.First(m =>
            m.Equals(dto.MedioPago.Trim(), StringComparison.OrdinalIgnoreCase));

        var nuevoPago = new Pago
        {
            PedidoId = dto.PedidoId,
            CajaId = cajaAbierta.Id,
            Importe = dto.Importe,
            MedioPago = medioNormalizado,
            Estado = EstadosPago.Aprobado,
            FechaHora = DateTime.Now
        };

        var registrado = await _pagoRepository.RegistrarPagoAsync(nuevoPago);

        return MapearADto(registrado, pedido.NumeroComanda);
    }

    private static PagoResponseDto MapearADto(Pago pago, string? numeroComanda = null)
    {
        return new PagoResponseDto
        {
            Id = pago.Id,
            PedidoId = pago.PedidoId,
            NumeroComanda = numeroComanda ?? pago.Pedido?.NumeroComanda ?? string.Empty,
            CajaId = pago.CajaId,
            Importe = pago.Importe,
            MedioPago = pago.MedioPago,
            Estado = pago.Estado,
            FechaHora = pago.FechaHora
        };
    }
}