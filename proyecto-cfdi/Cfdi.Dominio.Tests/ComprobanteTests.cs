using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class ComprobanteTests
{
    private static readonly Emisor EmisorDePrueba =
        new(Rfc.Crear("AAA010101AAA")!, "Empresa de Prueba");

    private static readonly Receptor ReceptorDePrueba =
        new(Rfc.Crear("XAXX010101000")!, "Cliente de Prueba", "G03");

    [Fact]
    public void Comprobante_GuardaSusDatos()
    {
        var cfdi = new Comprobante("A1", EmisorDePrueba, ReceptorDePrueba);

        Assert.Equal("A1", cfdi.Folio);
        Assert.Equal(EmisorDePrueba, cfdi.Emisor);
        Assert.Equal(ReceptorDePrueba, cfdi.Receptor);
    }

    [Fact]
    public void Comprobante_NaceVigente()
    {
        var cfdi = new Comprobante("A1", EmisorDePrueba, ReceptorDePrueba);

        Assert.Equal(EstatusCfdi.Vigente, cfdi.Estatus);
    }

    [Fact]
    public void Comprobante_SinFolioLanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new Comprobante(" ", EmisorDePrueba, ReceptorDePrueba));
    }

    [Fact]
    public void Comprobante_SinEmisorOReceptorLanzaExcepcion()
    {
        Assert.Throws<ArgumentNullException>(() => new Comprobante("A1", null!, ReceptorDePrueba));
        Assert.Throws<ArgumentNullException>(() => new Comprobante("A1", EmisorDePrueba, null!));
    }

    [Fact]
    public void Cancelar_CambiaElEstatus()
    {
        var cfdi = new Comprobante("A1", EmisorDePrueba, ReceptorDePrueba);

        cfdi.Cancelar();

        Assert.Equal(EstatusCfdi.Cancelado, cfdi.Estatus);
    }

    [Fact]
    public void Cancelar_DosVecesLanzaExcepcion()
    {
        var cfdi = new Comprobante("A1", EmisorDePrueba, ReceptorDePrueba);
        cfdi.Cancelar();

        Assert.Throws<InvalidOperationException>(() => cfdi.Cancelar());
    }

    [Fact]
    public void Comprobante_DosObjetosDistintosNoSonIguales()
    {
        var a = new Comprobante("A1", EmisorDePrueba, ReceptorDePrueba);
        var b = new Comprobante("A1", EmisorDePrueba, ReceptorDePrueba);

        Assert.NotEqual(a, b);
    }
}