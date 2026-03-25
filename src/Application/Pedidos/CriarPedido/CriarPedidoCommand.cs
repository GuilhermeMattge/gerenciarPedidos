using Domain.Entidades.Pedidos;
using Domain.Interfaces;
using MediatR;

namespace Application.Pedidos.CriarPedido;

public sealed record CriarPedidoCommand(string Nome, string? Descricao) : IRequest<Pedido>;

public sealed class CriarPedidoCommandHandler : IRequestHandler<CriarPedidoCommand, Pedido>
{
    private readonly IUnitOfWork _unitOfWork;

    public CriarPedidoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pedido> Handle(CriarPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = Pedido.Create(request.Nome, request.Descricao);

        await _unitOfWork.GetRepository<Pedido>().AdicionarAsync(pedido, cancellationToken);
        await _unitOfWork.SalvarAsync(cancellationToken);

        return pedido;
    }
}