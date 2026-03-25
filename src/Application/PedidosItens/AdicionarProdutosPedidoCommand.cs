using Domain.Entidades.Pedidos;
using Domain.Entidades.PedidosItens;
using Domain.Interfaces;
using MediatR;

namespace Application.PedidosItens;

public sealed record AdicionarProdutosPedidoCommand(
    int PedidoId,
    int ProdutoId,
    string NomeProduto,
    decimal PrecoUnitario,
    int Quantidade
) : IRequest<int>;

public sealed class AdicionarProdutosPedidoCommandHandler : IRequestHandler<AdicionarProdutosPedidoCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdicionarProdutosPedidoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(AdicionarProdutosPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _unitOfWork.GetRepository<Pedido>().ObterPorIdAsync(request.PedidoId, cancellationToken);
        if (pedido is null)
            throw new Exception("Pedido não encontrado.");

        var item = PedidoItem.Create(
            produtoId: request.ProdutoId,
            nomeProduto: request.NomeProduto,
            precoUnitario: request.PrecoUnitario,
            quantidade: request.Quantidade
        );

        pedido.AdicionarItem(item);

        _unitOfWork.GetRepository<Pedido>().Atualizar(pedido);
        await _unitOfWork.SalvarAsync(cancellationToken);

        return item.Id;
    }
}