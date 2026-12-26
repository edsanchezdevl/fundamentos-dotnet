using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class ImporteTests
{
    [Fact]
    public void Moneda_SinAsignarNoEsUnaMonedaValida()
    {
        Assert.False(Enum.IsDefined(default(Moneda)));
    }

    [Fact]
    public void Sumar_MismaMonedaRegresaLaSuma()
    {
        var a = new Importe(100m, Moneda.MXN);
        var b = new Importe(50m, Moneda.MXN);

        Assert.Equal(new Importe(150m, Moneda.MXN), a.Sumar(b));
    }

    [Fact]
    public void Sumar_MonedasDistintasLanzaExcepcion()
    {
        var pesos = new Importe(100m, Moneda.MXN);
        var dolares = new Importe(50m, Moneda.USD);

        Assert.Throws<InvalidOperationException>(() => pesos.Sumar(dolares));
    }

    [Fact]
    public void Redondear_LaMitadSubeAlSiguienteCentavo()
    {
        var importe = new Importe(0.125m, Moneda.MXN);

        Assert.Equal(new Importe(0.13m, Moneda.MXN), importe.Redondear());
    }

    [Fact]
    public void AplicarDescuento_ConDescuentoLoResta()
    {
        var importe = new Importe(1000m, Moneda.MXN);

        Assert.Equal(new Importe(900m, Moneda.MXN), importe.AplicarDescuento(100m));
    }

    [Fact]
    public void AplicarDescuento_SinDescuentoQuedaIgual()
    {
        var importe = new Importe(1000m, Moneda.MXN);

        Assert.Equal(importe, importe.AplicarDescuento(null));
    }

    [Fact]
    public void Desglosar_RegresaIvaYTotal()
    {
        var subtotal = new Importe(1000m, Moneda.USD);

        var (iva, total) = subtotal.Desglosar();

        Assert.Equal(new Importe(160m, Moneda.USD), iva);
        Assert.Equal(new Importe(1160m, Moneda.USD), total);
    }

    [Fact]
    public void Desglosar_ElIvaConservaLosCentavos()
    {
        var subtotal = new Importe(10.50m, Moneda.MXN);

        var (iva, total) = subtotal.Desglosar();

        Assert.Equal(new Importe(1.68m, Moneda.MXN), iva);
        Assert.Equal(new Importe(12.18m, Moneda.MXN), total);
    }

    [Fact]
    public void Desglosar_ElTotalQuedaConDosDecimales()
    {
        var subtotal = new Importe(10.005m, Moneda.MXN);

        var (iva, total) = subtotal.Desglosar();

        Assert.Equal(new Importe(1.60m, Moneda.MXN), iva);
        Assert.Equal(new Importe(11.61m, Moneda.MXN), total);
    }
}