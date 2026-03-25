using System.Linq.Expressions;
using Domain.Entidades;
using Domain.Interfaces;
using Infraestructure.ContextoBanco;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Repositories;

public sealed class Repository<TEntidade> : IRepository<TEntidade>
    where TEntidade : EntidadeBase
{
    private readonly DbSet<TEntidade> _dbSet;

    public Repository(ContextoAplicacao contexto)
    {
        _dbSet = contexto.Set<TEntidade>();
    }

    public async Task<TEntidade?> ObterPorIdAsync(int id, CancellationToken ct = default)
        => await _dbSet.FindAsync([id], ct);

    public async Task<IReadOnlyList<TEntidade>> ObterTodosAsync(CancellationToken ct = default)
        => await _dbSet.AsNoTracking().ToListAsync(ct);

    public async Task AdicionarAsync(TEntidade entidade, CancellationToken ct = default)
        => await _dbSet.AddAsync(entidade, ct);

    public void Atualizar(TEntidade entidade)
        => _dbSet.Update(entidade);

    public void Remover(TEntidade entidade)
        => _dbSet.Remove(entidade);

    public IQueryable<TEntidade> FindBy(Expression<Func<TEntidade, bool>> predicate)
        => _dbSet.Where(predicate);
}