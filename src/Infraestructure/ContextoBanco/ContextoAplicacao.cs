using Domain.Entidades.Pedidos;
using Domain.Entidades.PedidosItens;
using Domain.Entidades.Produtos;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.ContextoBanco;

public class ContextoAplicacao : DbContext
{
    public ContextoAplicacao(DbContextOptions<ContextoAplicacao> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos => Set<Produto>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public DbSet<PedidoItem> PedidoItens => Set<PedidoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoAplicacao).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}