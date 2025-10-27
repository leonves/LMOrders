using LMOrders.Application.DTOs;

namespace LMOrders.Application.Services;

public interface IPedidoService
{
    Task<PedidoResponse> CriarPedidoAsync(CriarPedidoRequest request);
    Task<PedidoResponse?> ObterPedidoPorIdAsync(Guid id);
}
