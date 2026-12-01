namespace GestaoDeCompras.Infra.Compras;

public sealed class CompraPersistida
{
  public Guid Id { get; set; }
  public DateTimeOffset CriadoEm { get; set; }
  public string Status { get; set; } = string.Empty;
  public ICollection<ItemCompraPersistido> Itens { get; set; } = new List<ItemCompraPersistido>();
}

public sealed class ItemCompraPersistido
{
  public int Id { get; set; }
  public Guid CompraId { get; set; }
  public int ObraId { get; set; }
  public decimal PrecoUnitario { get; set; }

  public CompraPersistida Compra { get; set; } = null!;
  public GestaoDeCompras.Dominio.Obras.Obra Obra { get; set; } = null!;
}
