using LMOrders.Application.DTOs;
using LMOrders.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LMOrders.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(IPedidoService pedidoService, ILogger<PedidosController> logger)
    {
        _pedidoService = pedidoService;
        _logger = logger;
    }

    /// <summary>
    /// Cria um novo pedido
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoRequest request)
    {
        try
        {
            if (request.ClienteId == Guid.Empty)
            {
                return BadRequest("ClienteId é obrigatório");
            }

            if (request.Itens == null || !request.Itens.Any())
            {
                return BadRequest("O pedido deve conter ao menos um item");
            }

            var pedido = await _pedidoService.CriarPedidoAsync(request);
            _logger.LogInformation("Pedido {PedidoId} criado com sucesso", pedido.Id);

            return CreatedAtAction(nameof(ObterPedido), new { id = pedido.Id }, pedido);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar pedido");
            return StatusCode(500, "Erro interno ao processar a solicitação");
        }
    }

    /// <summary>
    /// Obtém um pedido por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPedido(Guid id)
    {
        try
        {
            var pedido = await _pedidoService.ObterPedidoPorIdAsync(id);
            
            if (pedido == null)
            {
                return NotFound($"Pedido {id} não encontrado");
            }

            return Ok(pedido);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter pedido {PedidoId}", id);
            return StatusCode(500, "Erro interno ao processar a solicitação");
        }
    }
}
