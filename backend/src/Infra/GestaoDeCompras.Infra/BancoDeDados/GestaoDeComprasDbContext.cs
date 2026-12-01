using GestaoDeCompras.Dominio.Obras;
using GestaoDeCompras.Infra.Compras;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeCompras.Infra.BancoDeDados;

public sealed class GestaoDeComprasDbContext(
    DbContextOptions<GestaoDeComprasDbContext> options) : DbContext(options)
{
  public DbSet<Obra> Obras => Set<Obra>();
  public DbSet<CompraPersistida> Compras => Set<CompraPersistida>();
  public DbSet<ItemCompraPersistido> ItensCompra => Set<ItemCompraPersistido>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Obra>(obra =>
    {
      obra.ToTable("Obras_TB", "dbo");
      obra.HasKey(item => item.Id).HasName("PK_Obras_TB");
      obra.Property(item => item.Id).ValueGeneratedNever();
      obra.Property(item => item.Titulo).HasMaxLength(50).IsRequired();
      obra.Property(item => item.Imagem).HasMaxLength(500).IsRequired();
      obra.Property(item => item.Categoria).HasMaxLength(50).IsRequired();
      obra.Property(item => item.Preco).HasPrecision(18, 2).IsRequired();
    });

    modelBuilder.Entity<CompraPersistida>(compra =>
    {
      compra.ToTable("Compras_TB", "dbo");
      compra.HasKey(item => item.Id).HasName("PK_Compras_TB");
      compra.Property(item => item.Id).ValueGeneratedNever();
      compra.Property(item => item.CriadoEm)
          .HasColumnType("datetime2(7)")
          .HasConversion(
              valor => valor.UtcDateTime,
              valor => new DateTimeOffset(DateTime.SpecifyKind(valor, DateTimeKind.Utc)))
          .IsRequired();
      compra.Property(item => item.Status).HasMaxLength(30).IsRequired();

      compra.HasMany(item => item.Itens)
          .WithOne(item => item.Compra)
          .HasForeignKey(item => item.CompraId)
          .OnDelete(DeleteBehavior.Cascade)
          .HasConstraintName("FK_ItensCompra_Compras");
    });

    modelBuilder.Entity<ItemCompraPersistido>(item =>
    {
      item.ToTable("ItensCompra_TB", "dbo");
      item.HasKey(registro => registro.Id).HasName("PK_ItensCompra_TB");
      item.Property(registro => registro.Id).ValueGeneratedOnAdd();
      item.Property(registro => registro.CompraId).IsRequired();
      item.Property(registro => registro.ObraId).IsRequired();
      item.Property(registro => registro.PrecoUnitario)
          .HasPrecision(18, 2)
          .IsRequired();

      item.HasOne(registro => registro.Obra)
          .WithMany()
          .HasForeignKey(registro => registro.ObraId)
          .OnDelete(DeleteBehavior.Cascade)
          .HasConstraintName("FK_ItensCompra_Obras");
    });
  }
}
