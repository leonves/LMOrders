using LMOrders.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMOrders.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ClienteId).IsRequired();
            entity.Property(e => e.Data).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.ValorTotal).HasPrecision(18, 2);
        });
    }
}
