using LMOrders.Domain.Entities;

namespace LMOrders.Domain.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> GetByIdAsync(Guid id);
    Task AddAsync(Pedido pedido);
    Task UpdateAsync(Pedido pedido);
}
