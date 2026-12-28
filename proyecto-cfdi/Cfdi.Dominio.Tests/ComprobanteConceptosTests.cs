using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class ComprobanteConceptosTests
{
    private static Comprobante CrearComprobante() => new(
        "A1",
        new Emisor(Rfc.Crear("AAA010101AAA")!, "Empresa de Prueba"),
        new Receptor(Rfc.Crear("XAXX010101000")!, "Cliente de Prueba", "G03"));

    private static Concepto CrearConcepto(decimal cantidad, decimal precio, Moneda moneda = Moneda.MXN) =>
        new("Soporte", cantidad, new Importe(precio, moneda));

    [Fact]
    public void Comprobante_NaceSinConceptos()
    {
        Assert.Empty(CrearComprobante().Conceptos);
    }

    [Fact]
    public void AgregarConcepto_LoGuarda()
    {
        var cfdi = CrearComprobante();
        var concepto = CrearConcepto(1m, 100m);

        cfdi.AgregarConcepto(concepto);

        Assert.Single(cfdi.Conceptos);
        Assert.Equal(concepto, cfdi.Conceptos[0]);
    }

    [Fact]
    public void AgregarConcepto_ConNullLanzaExcepcion()
    {
        var cfdi = CrearComprobante();

        Assert.Throws<ArgumentNullException>(() => cfdi.AgregarConcepto(null!));
    }

    [Fact]
    public void AgregarConcepto_SiEstaCanceladoLanzaExcepcion()
    {
        var cfdi = CrearComprobante();
        cfdi.Cancelar();

        Assert.Throws<InvalidOperationException>(() => cfdi.AgregarConcepto(CrearConcepto(1m, 100m)));
    }

    [Fact]
    public void Conceptos_NoEntregaLaListaOriginal()
    {
        Assert.False(CrearComprobante().Conceptos is List<Concepto>);
    }

    [Fact]
    public void CalcularSubtotal_SumaLosConceptos()
    {
        var cfdi = CrearComprobante();
        cfdi.AgregarConcepto(CrearConcepto(2m, 100m));
        cfdi.AgregarConcepto(CrearConcepto(1m, 50.50m));

        Assert.Equal(new Importe(250.50m, Moneda.MXN), cfdi.CalcularSubtotal());
    }

    [Fact]
    public void CalcularSubtotal_SinConceptosLanzaExcepcion()
    {
        var cfdi = CrearComprobante();

        Assert.Throws<InvalidOperationException>(() => { cfdi.CalcularSubtotal(); });
    }

    [Fact]
    public void CalcularSubtotal_ConMonedasDistintasLanzaExcepcion()
    {
        var cfdi = CrearComprobante();
        cfdi.AgregarConcepto(CrearConcepto(1m, 100m, Moneda.MXN));
        cfdi.AgregarConcepto(CrearConcepto(1m, 100m, Moneda.USD));

        Assert.Throws<InvalidOperationException>(() => { cfdi.CalcularSubtotal(); });
    }

    [Fact]
    public void CalcularTotal_SumaElIva()
    {
        var cfdi = CrearComprobante();
        cfdi.AgregarConcepto(CrearConcepto(2m, 100m));
        cfdi.AgregarConcepto(CrearConcepto(1m, 50.50m));

        Assert.Equal(new Importe(290.58m, Moneda.MXN), cfdi.CalcularTotal());
    }

        [Fact]
    public void CalcularTotal_SinConceptosLanzaExcepcion()
    {
        var cfdi = CrearComprobante();

        Assert.Throws<InvalidOperationException>(() => { cfdi.CalcularTotal(); });
    }

    [Fact]
    public void CalcularTotal_CalculaElIvaPorConcepto()
    {
        var cfdi = CrearComprobante();
        cfdi.AgregarConcepto(CrearConcepto(1m, 10.03m));
        cfdi.AgregarConcepto(CrearConcepto(1m, 10.03m));
        cfdi.AgregarConcepto(CrearConcepto(1m, 10.03m));

        Assert.Equal(new Importe(34.89m, Moneda.MXN), cfdi.CalcularTotal());
    }
}