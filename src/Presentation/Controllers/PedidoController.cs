using Application.Pedidos.CriarPedido;
using Application.Pedidos.FecharPedido;
using Application.Pedidos.ListarPedidos;
using Application.Pedidos.ObterPedido;
using Domain.Entidades.Pedidos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidoController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> CriarPedidoAsync(
        [FromBody] CriarPedidoCommand command,
        CancellationToken cancellationToken)
    {
        return await _mediator.Send(command, cancellationToken);
    }
    [HttpPatch("{pedidoId}/fechar")]
    public async Task<IActionResult> FecharPedidoAsync(
        [FromRoute] int pedidoId,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(new FecharPedidoCommand(pedidoId), cancellationToken);
        return Ok("Pedido foi fechado com sucesso.");
    }
    [HttpGet("ListagemPedidos")]
    public async Task<ActionResult<IEnumerable<Pedido>>> ListarPedidosAsync(
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(new ListarPedidosCommand(), cancellationToken));
    }
    [HttpGet("{pedidoId}/ObterPedidosId")]
    public async Task<ActionResult<Pedido>> ObterPedidoAsync(
        [FromRoute] int pedidoId,
        CancellationToken cancellationToken)
    {
        return Ok(await _mediator.Send(new ObterPedidoCommand(pedidoId), cancellationToken));
    }
}