using Modulo01;

namespace Modulo01.Tests;

public class Tema01Tests
{
    [Fact]
    public void AplicarDescuento_CambiaLaFacturaOriginal()
    {
        var factura = new Factura { Folio = "A1", Total = 1000m };

        Tema01.AplicarDescuento(factura, 10m);

        Assert.Equal(900m, factura.Total);
    }

    [Fact]
    public void Duplicar_CopiaLosDatos()
    {
        var original = new Factura { Folio = "A1", Total = 1000m };

        var copia = Tema01.Duplicar(original);

        Assert.Equal("A1", copia.Folio);
        Assert.Equal(1000m, copia.Total);
    }

    [Fact]
    public void Duplicar_CambiarLaCopiaNoAfectaLaOriginal()
    {
        var original = new Factura { Folio = "A1", Total = 1000m };

        var copia = Tema01.Duplicar(original);
        copia.Total = 5m;

        Assert.NotSame(original, copia);
        Assert.Equal(1000m, original.Total);
    }

    [Fact]
    public void SumarIva_RegresaElNuevoImporteYNoCambiaElOriginal()
    {
        var importe = new Importe { Monto = 100m };

        var conIva = Tema01.SumarIva(importe);

        Assert.Equal(116m, conIva.Monto);
        Assert.Equal(100m, importe.Monto);
    }

    [Fact]
    public void DuplicarLista_AgregarALaCopiaNoAfectaLaOriginal()
    {
        var originales = new List<Factura> { new() { Folio = "A1", Total = 1000m } };

        var copia = Tema01.DuplicarLista(originales);
        copia.Add(new Factura { Folio = "A2" });

        Assert.Single(originales);
    }

    [Fact]
    public void DuplicarLista_CambiarUnaFacturaDeLaCopiaNoAfectaLaOriginal()
    {
        var originales = new List<Factura> { new() { Folio = "A1", Total = 1000m } };

        var copia = Tema01.DuplicarLista(originales);
        copia[0].Total = 5m;

        Assert.Equal("A1", copia[0].Folio);
        Assert.Equal(1000m, originales[0].Total);
    }
}
