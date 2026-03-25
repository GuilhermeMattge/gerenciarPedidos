using Domain.Entidades.Pedidos;
using Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Pedidos.RemoverPedidos;

public sealed record RemoverProdutoPedidoCommand(
    int PedidoId,
    int PedidoItemId
) : IRequest;

public sealed class RemoverProdutoPedidoCommandHandler : IRequestHandler<RemoverProdutoPedidoCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public RemoverProdutoPedidoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RemoverProdutoPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _unitOfWork.GetRepository<Pedido>()
            .FindBy(p => p.Id == request.PedidoId)
            .Include(p => p.Items)
            .FirstOrDefaultAsync(cancellationToken);

        if (pedido is null)
            throw new Exception("Pedido não encontrado.");

        var item = pedido.Items.FirstOrDefault(i => i.Id == request.PedidoItemId);
        if (item is null)
            throw new Exception("Item não encontrado no pedido.");

        pedido.RemoverItem(item);

        _unitOfWork.GetRepository<Pedido>().Atualizar(pedido);
        await _unitOfWork.SalvarAsync(cancellationToken);
    }
}