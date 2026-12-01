using GestaoDeCompras.Aplicacao.Compras;
using GestaoDeCompras.Aplicacao.Obras;
using GestaoDeCompras.Infra.BancoDeDados;
using GestaoDeCompras.Infra.Configuracao;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
  options.AddPolicy("FrontendLocal", policy =>
  {
    policy.SetIsOriginAllowed(origem =>
        Uri.TryCreate(origem, UriKind.Absolute, out var uri) && uri.IsLoopback)
      .AllowAnyHeader()
      .AllowAnyMethod();
  });
});

builder.Services.AddInfraestrutura(builder.Configuration);
builder.Services.AddScoped<ListarObras>();
builder.Services.AddScoped<RegistrarCompra>();
builder.Services.AddScoped<ConfirmarPagamentoCompra>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
  var dbContext = scope.ServiceProvider.GetRequiredService<GestaoDeComprasDbContext>();
  await InicializadorBancoDeDados.InicializarAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("FrontendLocal");

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
  var forecast = Enumerable.Range(1, 5).Select(index =>
      new WeatherForecast
      (
          DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
          Random.Shared.Next(-20, 55),
          summaries[Random.Shared.Next(summaries.Length)]
      ))
      .ToArray();
  return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/api/obras", async (ListarObras listarObras) =>
{
  var obras = await listarObras.ExecutarAsync();
  return Results.Ok(obras);
});

app.MapPost("/api/compras", async (
    RegistrarCompraRequest request,
    RegistrarCompra registrarCompra) =>
{
  var compra = await registrarCompra.ExecutarAsync(request.ObraIds);

  if (compra is null)
    return Results.BadRequest(new { mensagem = "A lista está vazia ou contém uma obra inválida." });

  return Results.Created($"/api/compras/{compra.Id}", compra);
});

app.MapPost("/api/compras/{id:guid}/confirmar-pagamento", async (
    Guid id,
    ConfirmarPagamentoCompra confirmarPagamento) =>
{
  var compra = await confirmarPagamento.ExecutarAsync(id);

  return compra is null
    ? Results.NotFound(new { mensagem = "Compra não encontrada." })
    : Results.Ok(compra);
});

app.Run();

public partial class Program { }

record RegistrarCompraRequest(List<int> ObraIds);

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
  public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
