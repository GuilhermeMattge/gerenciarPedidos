using Application.Pedidos.RemoverPedidos;
using Application.PedidosItens;
using Domain.Entidades.PedidosItens;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoItemController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidoItemController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<int>> AdicionarProduto(
        [FromBody] AdicionarProdutosPedidoCommand command,
        CancellationToken ct)
    {
        return await _mediator.Send(command, ct);
    }
    
    [HttpDelete("{pedidoItemId}")]
    public async Task<IActionResult> RemoverProduto(
        [FromRoute] int pedidoItemId,
        [FromQuery] int pedidoId,
        CancellationToken ct)
    {
        await _mediator.Send(new RemoverProdutoPedidoCommand(pedidoId, pedidoItemId), ct);
        return NoContent();
    }
}