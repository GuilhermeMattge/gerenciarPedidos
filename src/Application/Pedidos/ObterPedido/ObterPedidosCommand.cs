using Domain.Entidades.Pedidos;
using Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Pedidos.ObterPedido;

public sealed record ObterPedidoCommand(int PedidoId) : IRequest<Pedido>;

public sealed class ObterPedidoCommandHandler : IRequestHandler<ObterPedidoCommand, Pedido>
{
    private readonly IUnitOfWork _unitOfWork;

    public ObterPedidoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pedido> Handle(ObterPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _unitOfWork.GetRepository<Pedido>()
            .FindBy(p => p.Id == request.PedidoId)
            .Include(p => p.Items)
            .FirstOrDefaultAsync(cancellationToken);

        if (pedido is null)
            throw new Exception("Pedido não encontrado.");

        return pedido;
    }
}