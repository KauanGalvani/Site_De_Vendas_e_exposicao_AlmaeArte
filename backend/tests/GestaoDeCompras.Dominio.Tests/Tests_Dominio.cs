using GestaoDeCompras.Dominio.Compras;
using GestaoDeCompras.Dominio.Obras;

namespace GestaoDeCompras.Dominio.Tests.Compras;

[TestClass]
public class CompraTests
{
  [TestMethod]
  public void NovaCompra_DeveComecarAguardandoPagamento()
  {
    var compra = new Compra([CriarObra(1, 50m)]);

    Assert.AreEqual("Aguardando pagamento", compra.Status);
  }

  private static Obra CriarObra(int id, decimal preco) =>
      new(id, $"Obra {id}", $"/img/obra-{id}.jpg", "Pintura", preco);
}
