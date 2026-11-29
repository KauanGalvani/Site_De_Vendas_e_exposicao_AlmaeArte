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
}
