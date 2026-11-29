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

  [TestMethod]

  public void Total_DeveSomarOsPrecosDasObras()
  {
    var compra = new Compra([
      CriarObra(1,39.90m),
      CriarObra(2, 110m)
    ]);

    Assert.AreEqual(149.90m, compra.Total);
  }

  [TestMethod]
  public void ConfirmarPagamento_DeveAtualizarStatus()
  {
    var compra = new Compra([CriarObra(1, 50m)]);

    compra.ConfirmarPagamento();

    Assert.AreEqual("Pagamento confirmado", compra.Status);
  }


  private static Obra CriarObra(int id, decimal preco) =>
      new(id, $"Obra {id}", $"/img/obra-{id}.jpg", "Pintura", preco);
}
