using LMOrders.Domain.Entities;

namespace LMOrders.Domain.Repositories;

public interface IItemPedidoRepository
{
    Task<List<ItemPedido>> GetByPedidoIdAsync(Guid pedidoId);
    Task AddManyAsync(List<ItemPedido> itens);
}
