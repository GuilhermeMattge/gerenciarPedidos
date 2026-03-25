namespace Domain.Entidades.Produtos;

public sealed class Produto : EntidadeBase
{
    public string Nome { get; private set; }
    public string? Descricao { get; private set; }
    public int Quantidade { get; private set; }
    public decimal ValorUnitario { get; private set; }

    private Produto()
    {
    }

    public static Produto Create(string nome, string? descricao, int quantidade, decimal valorUnitario)
    {
        return new Produto
        {
            Nome = nome,
            Descricao = descricao,
            Quantidade = quantidade,
            ValorUnitario = valorUnitario,
            DataCadastro = DateTime.UtcNow,
        };
    }
}