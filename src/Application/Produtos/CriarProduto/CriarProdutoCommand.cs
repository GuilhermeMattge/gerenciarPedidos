using Domain.Entidades.Produtos;
using Domain.Interfaces;
using MediatR;

namespace Application.Produtos.CriarProduto;

public sealed record CriarProdutoCommand(string Nome, string? Descricao, int Quantidade, decimal ValorUnitario)
    : IRequest<Produto>;

public sealed class CriarProdutoCommandHandler : IRequestHandler<CriarProdutoCommand, Produto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CriarProdutoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Produto> Handle(CriarProdutoCommand request, CancellationToken cancellationToken)
    {
        var produto = Produto.Create(request.Nome, request.Descricao, request.Quantidade, request.ValorUnitario);

        await _unitOfWork.GetRepository<Produto>().AdicionarAsync(produto, cancellationToken);
        await _unitOfWork.SalvarAsync(cancellationToken);

        return produto;
    }
}