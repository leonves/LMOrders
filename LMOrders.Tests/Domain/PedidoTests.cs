using LMOrders.Domain.Entities;
using Xunit;

namespace LMOrders.Tests.Domain;

public class PedidoTests
{
    [Fact]
    public void Pedido_DeveCriarComStatusCriado()
    {
        // Arrange
        var clienteId = Guid.NewGuid();

        // Act
        var pedido = new Pedido(clienteId);

        // Assert
        Assert.NotEqual(Guid.Empty, pedido.Id);
        Assert.Equal(clienteId, pedido.ClienteId);
        Assert.Equal(StatusPedido.Criado, pedido.Status);
        Assert.Equal(0, pedido.ValorTotal);
    }

    [Fact]
    public void CalcularValorTotal_DeveAtualizarValorCorretamente()
    {
        // Arrange
        var pedido = new Pedido(Guid.NewGuid());
        var valorEsperado = 150.50m;

        // Act
        pedido.CalcularValorTotal(valorEsperado);

        // Assert
        Assert.Equal(valorEsperado, pedido.ValorTotal);
    }

    [Fact]
    public void AtualizarStatus_DeveAlterarStatusCorretamente()
    {
        // Arrange
        var pedido = new Pedido(Guid.NewGuid());

        // Act
        pedido.AtualizarStatus(StatusPedido.Confirmado);

        // Assert
        Assert.Equal(StatusPedido.Confirmado, pedido.Status);
    }

    [Fact]
    public void ItemPedido_DeveCalcularSubtotalCorretamente()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var quantidade = 3;
        var precoUnitario = 25.50m;

        // Act
        var item = new ItemPedido(pedidoId, "Produto Teste", quantidade, precoUnitario);

        // Assert
        Assert.Equal(76.50m, item.Subtotal);
        Assert.Equal(pedidoId, item.PedidoId);
        Assert.NotEqual(Guid.Empty, item.Id);
    }
}
