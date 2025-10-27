namespace LMOrders.Domain.Events;

public interface IPedidoEventPublisher
{
    Task PublishPedidoCriadoAsync(PedidoCriadoEvent evento);
}

public class PedidoCriadoEvent
{
    public Guid PedidoId { get; set; }
    public Guid ClienteId { get; set; }
    public DateTime Data { get; set; }
    public decimal ValorTotal { get; set; }
}
