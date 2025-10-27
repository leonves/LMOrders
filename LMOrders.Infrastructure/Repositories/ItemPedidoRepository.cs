using LMOrders.Domain.Entities;
using LMOrders.Domain.Repositories;
using LMOrders.Infrastructure.Data;
using MongoDB.Driver;

namespace LMOrders.Infrastructure.Repositories;

public class ItemPedidoRepository : IItemPedidoRepository
{
    private readonly MongoDbContext _context;

    public ItemPedidoRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<List<ItemPedido>> GetByPedidoIdAsync(Guid pedidoId)
    {
        var filter = Builders<ItemPedido>.Filter.Eq(i => i.PedidoId, pedidoId);
        return await _context.ItensPedido.Find(filter).ToListAsync();
    }

    public async Task AddManyAsync(List<ItemPedido> itens)
    {
        await _context.ItensPedido.InsertManyAsync(itens);
    }
}
