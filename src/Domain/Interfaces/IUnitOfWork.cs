using Domain.Entidades;

namespace Domain.Interfaces;

public interface IUnitOfWork
{
    IRepository<TEntidade> GetRepository<TEntidade>() where TEntidade : EntidadeBase;
    Task<int> SalvarAsync(CancellationToken ct = default);
}