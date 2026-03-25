using System.Linq.Expressions;
using Domain.Entidades;

namespace Domain.Interfaces;

public interface IRepository<TEntidade> where TEntidade : EntidadeBase
{
    Task<TEntidade?> ObterPorIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<TEntidade>> ObterTodosAsync(CancellationToken ct = default);
    Task AdicionarAsync(TEntidade entidade, CancellationToken ct = default);
    void Atualizar(TEntidade entidade);
    void Remover(TEntidade entidade);
    
    IQueryable<TEntidade> FindBy(Expression<Func<TEntidade, bool>> predicate);
}