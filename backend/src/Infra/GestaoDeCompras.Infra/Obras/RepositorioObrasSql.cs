using GestaoDeCompras.Dominio.Obras;
using GestaoDeCompras.Infra.BancoDeDados;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeCompras.Infra.Obras;

public sealed class RepositorioObrasSql(GestaoDeComprasDbContext dbContext) : IRepositorioObras
{
  public async Task<IReadOnlyList<Obra>> ListarAsync()
  {
    return await dbContext.Obras
        .AsNoTracking()
        .OrderBy(obra => obra.Id)
        .ToListAsync();
  }
}
