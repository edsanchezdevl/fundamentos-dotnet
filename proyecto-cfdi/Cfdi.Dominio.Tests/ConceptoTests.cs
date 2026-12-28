using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class ConceptoTests
{
    private static readonly Importe CienPesos = new(100m, Moneda.MXN);

    [Fact]
    public void Concepto_GuardaSusDatos()
    {
        var concepto = new Concepto("Soporte", 2m, CienPesos);

        Assert.Equal("Soporte", concepto.Descripcion);
        Assert.Equal(2m, concepto.Cantidad);
        Assert.Equal(CienPesos, concepto.PrecioUnitario);
    }

    [Fact]
    public void Concepto_SinDescripcionLanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new Concepto("", 1m, CienPesos));
        Assert.Throws<ArgumentException>(() => new Concepto("   ", 1m, CienPesos));
    }

    [Fact]
    public void Concepto_ConCantidadCeroONegativaLanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Concepto("Soporte", 0m, CienPesos));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Concepto("Soporte", -1m, CienPesos));
    }

    [Fact]
    public void CalcularImporte_MultiplicaCantidadPorPrecio()
    {
        var concepto = new Concepto("Soporte", 1.5m, new Importe(100m, Moneda.USD));

        Assert.Equal(new Importe(150m, Moneda.USD), concepto.CalcularImporte());
    }

    [Fact]
    public void CalcularImporte_RedondeaADosDecimales()
    {
        // 3 x 0.335 = 1.005
        var concepto = new Concepto("Tornillo", 3m, new Importe(0.335m, Moneda.MXN));

        Assert.Equal(new Importe(1.01m, Moneda.MXN), concepto.CalcularImporte());
    }

    [Fact]
    public void Concepto_ConLosMismosDatosSonIguales()
    {
        var a = new Concepto("Soporte", 2m, CienPesos);
        var b = new Concepto("Soporte", 2m, CienPesos);

        Assert.Equal(a, b);
    }
}