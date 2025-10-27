namespace LMOrders.Domain.Entities;

public class Pedido
{
    public Guid Id { get; private set; }
    public Guid ClienteId { get; private set; }
    public DateTime Data { get; private set; }
    public StatusPedido Status { get; private set; }
    public decimal ValorTotal { get; private set; }

    public Pedido(Guid clienteId)
    {
        Id = Guid.NewGuid();
        ClienteId = clienteId;
        Data = DateTime.UtcNow;
        Status = StatusPedido.Criado;
        ValorTotal = 0;
    }

    private Pedido() { }

    public void CalcularValorTotal(decimal valor)
    {
        ValorTotal = valor;
    }

    public void AtualizarStatus(StatusPedido novoStatus)
    {
        Status = novoStatus;
    }
}
