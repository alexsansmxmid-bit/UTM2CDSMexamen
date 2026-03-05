using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class FoodCampusContext : DbContext
{
    public DbSet<Restaurante> Restaurantes { get; set; } = null!;
    public DbSet<Platillo> Platillos { get; set; } = null!;
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Pedido> Pedidos { get; set; } = null!;
    public DbSet<DetallePedido> DetallesPedido { get; set; } = null!;

    public FoodCampusContext(DbContextOptions<FoodCampusContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Restaurante>(entity =>
        {
            entity.ToTable("Restaurante");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Especialidad).HasMaxLength(100);

            entity.HasMany(e => e.Menu)
                  .WithOne()
                  .HasForeignKey(p => p.RestauranteId);
        });

        modelBuilder.Entity<Platillo>(entity =>
        {
            entity.ToTable("Platillo");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Direccion).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedido");
            entity.HasKey(e => e.IdPedido);
            entity.Property(e => e.CostoEnvio).HasColumnType("decimal(10,2)");
            
            entity.HasOne(e => e.Usuario)
                  .WithMany()
                  .HasForeignKey(e => e.IdUsuario);

            entity.HasMany(e => e.Detalles)
                  .WithOne(d => d.Pedido)
                  .HasForeignKey(d => d.IdPedido);
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.ToTable("DetallePedido");
            entity.HasKey(e => e.IdDetalle);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10,2)");
        });
    }
}
