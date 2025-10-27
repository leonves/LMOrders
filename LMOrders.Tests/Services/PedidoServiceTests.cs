using LMOrders.Application.DTOs;
using LMOrders.Application.Services;
using LMOrders.Domain.Entities;
using LMOrders.Domain.Events;
using LMOrders.Domain.Repositories;
using Moq;
using Xunit;

namespace LMOrders.Tests.Services;

public class PedidoServiceTests
{
    private readonly Mock<IPedidoRepository> _mockPedidoRepo;
    private readonly Mock<IItemPedidoRepository> _mockItemRepo;
    private readonly Mock<IPedidoEventPublisher> _mockEventPublisher;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly PedidoService _service;

    public PedidoServiceTests()
    {
        _mockPedidoRepo = new Mock<IPedidoRepository>();
        _mockItemRepo = new Mock<IItemPedidoRepository>();
        _mockEventPublisher = new Mock<IPedidoEventPublisher>();
        _mockCacheService = new Mock<ICacheService>();
        _service = new PedidoService(
            _mockPedidoRepo.Object,
            _mockItemRepo.Object,
            _mockEventPublisher.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task CriarPedido_DeveCalcularValorTotalCorretamente()
    {
        // Arrange
        var request = new CriarPedidoRequest
        {
            ClienteId = Guid.NewGuid(),
            Itens = new List<ItemPedidoDto>
            {
                new() { Produto = "Produto A", Quantidade = 2, PrecoUnitario = 10.00m },
                new() { Produto = "Produto B", Quantidade = 1, PrecoUnitario = 15.00m }
            }
        };

        // Act
        var result = await _service.CriarPedidoAsync(request);

        // Assert
        Assert.Equal(35.00m, result.ValorTotal);
        Assert.Equal(2, result.Itens.Count);
        _mockPedidoRepo.Verify(r => r.AddAsync(It.IsAny<Pedido>()), Times.Once);
        _mockItemRepo.Verify(r => r.AddManyAsync(It.IsAny<List<ItemPedido>>()), Times.Once);
        _mockEventPublisher.Verify(p => p.PublishPedidoCriadoAsync(It.IsAny<PedidoCriadoEvent>()), Times.Once);
    }

    [Fact]
    public async Task CriarPedido_DeveCriarPedidoComStatusCriado()
    {
        // Arrange
        var request = new CriarPedidoRequest
        {
            ClienteId = Guid.NewGuid(),
            Itens = new List<ItemPedidoDto>
            {
                new() { Produto = "Produto A", Quantidade = 1, PrecoUnitario = 100.00m }
            }
        };

        // Act
        var result = await _service.CriarPedidoAsync(request);

        // Assert
        Assert.Equal("Criado", result.Status);
        Assert.Equal(request.ClienteId, result.ClienteId);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Fact]
    public async Task ObterPedidoPorId_DeveRetornarNullQuandoPedidoNaoExiste()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        _mockCacheService.Setup(c => c.GetAsync<PedidoResponse>(It.IsAny<string>()))
            .ReturnsAsync((PedidoResponse?)null);
        _mockPedidoRepo.Setup(r => r.GetByIdAsync(pedidoId))
            .ReturnsAsync((Pedido?)null);

        // Act
        var result = await _service.ObterPedidoPorIdAsync(pedidoId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ObterPedidoPorId_DeveRetornarDoCacheSeDisponivel()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var cachedPedido = new PedidoResponse
        {
            Id = pedidoId,
            ClienteId = Guid.NewGuid(),
            Data = DateTime.UtcNow,
            Status = "Criado",
            ValorTotal = 100.00m,
            Itens = new List<ItemPedidoResponse>()
        };

        _mockCacheService.Setup(c => c.GetAsync<PedidoResponse>($"pedido:{pedidoId}"))
            .ReturnsAsync(cachedPedido);

        // Act
        var result = await _service.ObterPedidoPorIdAsync(pedidoId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(pedidoId, result.Id);
        _mockPedidoRepo.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task ObterPedidoPorId_DeveCachearResultadoQuandoBuscaNoBanco()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pedido = new Pedido(Guid.NewGuid());
        pedido.CalcularValorTotal(100.00m);
        
        var itens = new List<ItemPedido>
        {
            new ItemPedido(pedidoId, "Produto A", 1, 100.00m)
        };

        _mockCacheService.Setup(c => c.GetAsync<PedidoResponse>(It.IsAny<string>()))
            .ReturnsAsync((PedidoResponse?)null);
        _mockPedidoRepo.Setup(r => r.GetByIdAsync(pedidoId))
            .ReturnsAsync(pedido);
        _mockItemRepo.Setup(r => r.GetByPedidoIdAsync(pedidoId))
            .ReturnsAsync(itens);

        // Act
        var result = await _service.ObterPedidoPorIdAsync(pedidoId);

        // Assert
        Assert.NotNull(result);
        _mockCacheService.Verify(c => c.SetAsync(
            It.IsAny<string>(), 
            It.IsAny<PedidoResponse>(), 
            TimeSpan.FromMinutes(2)), Times.Once);
    }
}
