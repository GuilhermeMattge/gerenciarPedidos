namespace Domain.Entidades;

public abstract class EntidadeBase
{
    public int Id { get; init; }
    
    public DateTime DataCadastro { get; protected set; }
    
    public DateTime? DataAtualizacao { get; protected set; }
}