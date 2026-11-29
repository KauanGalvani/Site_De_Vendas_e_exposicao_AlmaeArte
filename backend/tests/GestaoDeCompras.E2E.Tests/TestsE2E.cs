using Microsoft.Playwright;

namespace GestaoDeCompras.E2E.Tests;

[TestClass]
public class CompraE2ETests : PageTest
{
  [TestMethod]
  public async Task Visitante_DeveCompletarCompraSimulada()
  {
    await Page.GotoAsync("http://localhost:4200");

    await Expect(
        Page.GetByRole(AriaRole.Heading, new() { Name = "Galeria de obras" })
    ).ToBeVisibleAsync();

    await Page.GetByRole(
        AriaRole.Button,
        new() { Name = "Adicionar ao carrinho" }
    ).First.ClickAsync();

    await Page.Locator("#compra").ScrollIntoViewIfNeededAsync();

    await Page.GetByRole(
        AriaRole.Button,
        new() { Name = "Continuar com 1 obra" }
    ).ClickAsync();

    await Expect(Page).ToHaveURLAsync(new Regex(".*/pagamento"));

    await Page.GetByRole(
        AriaRole.Button,
        new() { Name = "Confirmar pagamento" }
    ).ClickAsync();

    await Expect(
        Page.GetByRole(AriaRole.Status)
    ).ToHaveTextAsync("Pagamento confirmado.");
  }
}
