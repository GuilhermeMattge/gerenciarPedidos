using Domain.Entidades;
using Domain.Interfaces;
using Infraestructure.ContextoBanco;

namespace Infraestructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ContextoAplicacao _contexto;
    private readonly Dictionary<Type, object> _repositorios = new();

    public UnitOfWork(ContextoAplicacao contexto)
    {
        _contexto = contexto;
    }

    public IRepository<TEntidade> GetRepository<TEntidade>()
        where TEntidade : EntidadeBase
    {
        var tipo = typeof(TEntidade);

        if (!_repositorios.TryGetValue(tipo, out var repo))
        {
            repo = new Repository<TEntidade>(_contexto);
            _repositorios[tipo] = repo;
        }

        return (IRepository<TEntidade>)repo;
    }

    public async Task<int> SalvarAsync(CancellationToken ct = default)
        => await _contexto.SaveChangesAsync(ct);
}