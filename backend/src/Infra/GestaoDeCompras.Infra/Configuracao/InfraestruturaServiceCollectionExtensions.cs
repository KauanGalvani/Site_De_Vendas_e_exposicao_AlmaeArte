using GestaoDeCompras.Dominio.Compras;
using GestaoDeCompras.Dominio.Obras;
using GestaoDeCompras.Infra.BancoDeDados;
using GestaoDeCompras.Infra.Compras;
using GestaoDeCompras.Infra.Obras;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestaoDeCompras.Infra.Configuracao;

public static class InfraestruturaServiceCollectionExtensions
{
  public static IServiceCollection AddInfraestrutura(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("GestaoDeCompras");

    if (string.IsNullOrWhiteSpace(connectionString))
      throw new InvalidOperationException("A connection string 'GestaoDeCompras' não foi configurada.");

    services.AddDbContext<GestaoDeComprasDbContext>(options =>
        options.UseSqlServer(connectionString));

    services.AddScoped<IRepositorioObras, RepositorioObrasSql>();
    services.AddScoped<IRepositorioCompra, RepositorioCompraSql>();

    return services;
  }
}
