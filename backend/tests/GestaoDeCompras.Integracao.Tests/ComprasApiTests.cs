using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GestaoDeCompras.Integracao.Tests;

[TestClass]
public class ComprasApiTests
{
  [TestMethod]
  public async Task ListarObras_DeveRetornarListaComSucesso()
  {
    await using var fabrica = new WebApplicationFactory<Program>();
    using var cliente = fabrica.CreateClient();

    using var resposta = await cliente.GetAsync("/api/obras");

    Assert.AreEqual(HttpStatusCode.OK, resposta.StatusCode);

    var obras = await resposta.Content.ReadFromJsonAsync<JsonElement>();
    Assert.AreEqual(JsonValueKind.Array, obras.ValueKind);
    Assert.IsTrue(obras.GetArrayLength() > 0);
  }

  [TestMethod]
  public async Task RegistrarCompra_DeveRetornarCompraCriada()
  {
    await using var fabrica = new WebApplicationFactory<Program>();
    using var cliente = fabrica.CreateClient();

    using var resposta = await cliente.PostAsJsonAsync(
        "/api/compras",
        new { obraIds = new[] { 1 } });

    Assert.AreEqual(HttpStatusCode.Created, resposta.StatusCode);

    var compra = await resposta.Content.ReadFromJsonAsync<JsonElement>();

    Assert.AreEqual(39.90m, compra.GetProperty("total").GetDecimal());
    Assert.AreEqual(
        "Aguardando pagamento",
        compra.GetProperty("status").GetString());
  }

  [TestMethod]
  public async Task RegistrarCompra_DeveRejeitarObraInexistente()
  {
    await using var fabrica = new WebApplicationFactory<Program>();
    using var cliente = fabrica.CreateClient();

    using var resposta = await cliente.PostAsJsonAsync(
        "/api/compras",
        new { obraIds = new[] { 999 } });

    Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);
  }

  [TestMethod]
  public async Task RegistrarCompra_DeveRejeitarListaVazia()
  {
    await using var fabrica = new WebApplicationFactory<Program>();
    using var cliente = fabrica.CreateClient();

    using var resposta = await cliente.PostAsJsonAsync(
        "/api/compras",
        new { obraIds = Array.Empty<int>() });

    Assert.AreEqual(HttpStatusCode.BadRequest, resposta.StatusCode);
  }

  [TestMethod]
  public async Task ConfirmarPagamento_DeveAtualizarStatusDaCompra()
  {
    await using var fabrica = new WebApplicationFactory<Program>();
    using var cliente = fabrica.CreateClient();

    using var criacao = await cliente.PostAsJsonAsync(
        "/api/compras",
        new { obraIds = new[] { 1 } });

    Assert.AreEqual(HttpStatusCode.Created, criacao.StatusCode);

    var compraCriada = await criacao.Content.ReadFromJsonAsync<JsonElement>();
    var id = compraCriada.GetProperty("id").GetString();

    Assert.IsNotNull(id);

    using var confirmacao = await cliente.PostAsJsonAsync(
        $"/api/compras/{id}/confirmar-pagamento",
        new { });

    Assert.AreEqual(HttpStatusCode.OK, confirmacao.StatusCode);

    var compraAtualizada =
        await confirmacao.Content.ReadFromJsonAsync<JsonElement>();

    Assert.AreEqual(
        "Pagamento confirmado",
        compraAtualizada.GetProperty("status").GetString());
  }

  [TestMethod]
  public async Task ConfirmarPagamento_DeveRetornarNaoEncontradoParaCompraInexistente()
  {
    await using var fabrica = new WebApplicationFactory<Program>();
    using var cliente = fabrica.CreateClient();

    var idInexistente = Guid.NewGuid();

    using var resposta = await cliente.PostAsJsonAsync(
        $"/api/compras/{idInexistente}/confirmar-pagamento",
        new { });

    Assert.AreEqual(HttpStatusCode.NotFound, resposta.StatusCode);
  }
}
