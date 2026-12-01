using GestaoDeCompras.Dominio.Compras;
using GestaoDeCompras.Dominio.Obras;
using GestaoDeCompras.Infra.BancoDeDados;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeCompras.Infra.Compras;

public sealed class RepositorioCompraSql(GestaoDeComprasDbContext dbContext) : IRepositorioCompra
{
  public async Task<IReadOnlyList<Compra>> ListarAsync()
  {
    var compras = await dbContext.Compras
        .AsNoTracking()
        .Include(compra => compra.Itens)
        .ThenInclude(item => item.Obra)
        .ToListAsync();

    return compras.Select(ParaDominio).ToList();
  }

  public async Task<Compra?> ObterPorIdAsync(Guid id)
  {
    var compra = await dbContext.Compras
        .AsNoTracking()
        .Include(item => item.Itens)
        .ThenInclude(item => item.Obra)
        .SingleOrDefaultAsync(item => item.Id == id);

    return compra is null ? null : ParaDominio(compra);
  }

  public async Task<Compra> RegistrarAsync(Compra compra)
  {
    var registro = new CompraPersistida
    {
      Id = compra.Id,
      CriadoEm = compra.CriadoEm.UtcDateTime,
      Status = compra.Status,
      Itens = compra.Obras.Select(obra => new ItemCompraPersistido
      {
        Id = Guid.NewGuid(),
        CompraId = compra.Id,
        ObraId = obra.Id,
        PrecoUnitario = obra.Preco
      }).ToList()
    };

    dbContext.Compras.Add(registro);
    await dbContext.SaveChangesAsync();

    return compra;
  }

  public async Task AtualizarAsync(Compra compra)
  {
    var registro = await dbContext.Compras
        .SingleOrDefaultAsync(item => item.Id == compra.Id);

    if (registro is null)
      throw new InvalidOperationException($"A compra {compra.Id} não foi encontrada para atualização.");

    registro.Status = compra.Status;
    await dbContext.SaveChangesAsync();
  }

  private static Compra ParaDominio(CompraPersistida registro)
  {
    var obras = registro.Itens
        .OrderBy(item => item.Id)
        .Select(item => new Obra(
            item.Obra.Id,
            item.Obra.Titulo,
            item.Obra.Imagem,
            item.Obra.Categoria,
            item.PrecoUnitario))
        .ToList();

    var criadoEmUtc = new DateTimeOffset(
        DateTime.SpecifyKind(registro.CriadoEm, DateTimeKind.Utc));

    return Compra.Restaurar(registro.Id, criadoEmUtc, obras, registro.Status);
  }
}
