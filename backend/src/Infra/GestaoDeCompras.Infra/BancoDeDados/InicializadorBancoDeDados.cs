using Microsoft.EntityFrameworkCore;

namespace GestaoDeCompras.Infra.BancoDeDados;

public static class InicializadorBancoDeDados
{
  public static async Task InicializarAsync(GestaoDeComprasDbContext dbContext)
  {
    await dbContext.Database.EnsureCreatedAsync();

    if (await dbContext.Obras.AnyAsync())
      return;

    dbContext.Obras.AddRange(ObrasIniciais.Todas);
    await dbContext.SaveChangesAsync();
  }
}
