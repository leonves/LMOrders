using LMOrders.Application.DTOs;
using LMOrders.Domain.Entities;
using LMOrders.Domain.Events;
using LMOrders.Domain.Repositories;

namespace LMOrders.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IItemPedidoRepository _itemPedidoRepository;
    private readonly IPedidoEventPublisher _eventPublisher;
    private readonly ICacheService _cacheService;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IItemPedidoRepository itemPedidoRepository,
        IPedidoEventPublisher eventPublisher,
        ICacheService cacheService)
    {
        _pedidoRepository = pedidoRepository;
        _itemPedidoRepository = itemPedidoRepository;
        _eventPublisher = eventPublisher;
        _cacheService = cacheService;
    }

    public async Task<PedidoResponse> CriarPedidoAsync(CriarPedidoRequest request)
    {
        var pedido = new Pedido(request.ClienteId);

        var itens = request.Itens.Select(i => new ItemPedido(
            pedido.Id,
            i.Produto,
            i.Quantidade,
            i.PrecoUnitario
        )).ToList();

        var valorTotal = itens.Sum(i => i.Subtotal);

        pedido.CalcularValorTotal(valorTotal);

        await _pedidoRepository.AddAsync(pedido);
        
        await _itemPedidoRepository.AddManyAsync(itens);

        await _eventPublisher.PublishPedidoCriadoAsync(new PedidoCriadoEvent
        {
            PedidoId = pedido.Id,
            ClienteId = pedido.ClienteId,
            Data = pedido.Data,
            ValorTotal = pedido.ValorTotal
        });

        return MapToResponse(pedido, itens);
    }

    public async Task<PedidoResponse?> ObterPedidoPorIdAsync(Guid id)
    {
        var cacheKey = $"pedido:{id}";
        var cachedPedido = await _cacheService.GetAsync<PedidoResponse>(cacheKey);
        if (cachedPedido != null)
        {
            return cachedPedido;
        }

        var pedido = await _pedidoRepository.GetByIdAsync(id);
        if (pedido is null)
        {
            return null;
        }

        var itens = await _itemPedidoRepository.GetByPedidoIdAsync(id);

        var response = MapToResponse(pedido, itens);

        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(2));

        return response;
    }

    private static PedidoResponse MapToResponse(Pedido pedido, List<ItemPedido> itens)
    {
        return new PedidoResponse
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            Data = pedido.Data,
            Status = pedido.Status.ToString(),
            ValorTotal = pedido.ValorTotal,
            Itens = itens.Select(i => new ItemPedidoResponse
            {
                Id = i.Id,
                Produto = i.Produto,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }
}
