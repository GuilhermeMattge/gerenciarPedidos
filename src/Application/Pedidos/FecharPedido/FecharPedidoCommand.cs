using Domain.Entidades.Pedidos;
using Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Pedidos.FecharPedido;

public sealed record FecharPedidoCommand(int PedidoId) : IRequest;

public sealed class FecharPedidoCommandHandler : IRequestHandler<FecharPedidoCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public FecharPedidoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(FecharPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _unitOfWork.GetRepository<Pedido>()
            .FindBy(p => p.Id == request.PedidoId)
            .Include(p => p.Items)
            .FirstOrDefaultAsync(cancellationToken);

        if (pedido is null)
            throw new Exception("Pedido não encontrado.");
        
        pedido.FecharPedido();

        _unitOfWork.GetRepository<Pedido>().Atualizar(pedido);
        await _unitOfWork.SalvarAsync(cancellationToken);
    }
}