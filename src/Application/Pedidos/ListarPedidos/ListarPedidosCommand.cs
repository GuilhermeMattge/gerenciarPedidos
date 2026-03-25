using Domain.Entidades.Pedidos;
using Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Pedidos.ListarPedidos;

public sealed record ListarPedidosCommand() : IRequest<IEnumerable<Pedido>>;

public sealed class ListarPedidosCommandHandler : IRequestHandler<ListarPedidosCommand, IEnumerable<Pedido>>
{
    private readonly IUnitOfWork _unitOfWork;

    public ListarPedidosCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Pedido>> Handle(ListarPedidosCommand request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.GetRepository<Pedido>()
            .FindBy(p => true)
            .Include(p => p.Items)
            .ToListAsync(cancellationToken);
    }
}