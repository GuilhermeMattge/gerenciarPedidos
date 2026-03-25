using Domain.Entidades.PedidosItens;

namespace Domain.Entidades.Pedidos;

public sealed class Pedido : EntidadeBase
{
    private List<PedidoItem> _items = [];

    public string Nome { get; private set; }
    public string? Descricao { get; private set; }
    public bool Fechado { get; private set; }

    public decimal ValorTotal => _items.Sum(x => x.ValorTotal);

    public IReadOnlyCollection<PedidoItem> Items => _items.AsReadOnly();

    private Pedido()
    {
    }

    public static Pedido Create(string nome, string? descricao)
    {
        return new Pedido
        {
            Nome = nome,
            Descricao = descricao,
            DataCadastro = DateTime.UtcNow,
            Fechado = false
        };
    }

    public void FecharPedido()
    {
        if (Items.Count == 0)
        {
            throw new Exception("Não é possivel fechar um Pedido sem Itens.");
        }
        Fechado = true;
    }

    public void AdicionarItem(PedidoItem item)
    {
        _items.Add(item);
    }
    public void RemoverItem(PedidoItem item)
    {
        _items.Remove(item);
    }
    
}