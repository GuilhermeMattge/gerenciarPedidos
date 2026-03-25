using Domain.Entidades.Pedidos;
using Domain.Entidades.Produtos;

namespace Domain.Entidades.PedidosItens;

public sealed class PedidoItem : EntidadeBase
{
    public int PedidoId { get; private set; }
    public Pedido Pedido { get; private set; }
    public int ProdutoId { get; private set; }
    public Produto Produto { get; private set; }
    public string NomeProduto { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public int Quantidade { get; private set; }

    public decimal ValorTotal => PrecoUnitario * Quantidade;

    private PedidoItem()
    {
    }

    public static PedidoItem Create(int produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
    {
        return new PedidoItem
        {
            ProdutoId = produtoId,
            NomeProduto = nomeProduto,
            PrecoUnitario = precoUnitario,
            Quantidade = quantidade,
            DataCadastro = DateTime.UtcNow,
        };
    }
}