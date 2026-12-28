using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class EmisorTests
{
    // El ! le dice al compilador que aquí no es null. Es un RFC de prueba válido.
    private static readonly Rfc RfcValido = Rfc.Crear("AAA010101AAA")!;

    [Fact]
    public void Emisor_GuardaSusDatos()
    {
        var emisor = new Emisor(RfcValido, "Empresa de Prueba");

        Assert.Equal(RfcValido, emisor.Rfc);
        Assert.Equal("Empresa de Prueba", emisor.Nombre);
    }

    [Fact]
    public void Emisor_SinRfcLanzaExcepcion()
    {
        Assert.Throws<ArgumentNullException>(() => new Emisor(null!, "Empresa de Prueba"));
    }

    [Fact]
    public void Emisor_SinNombreLanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new Emisor(RfcValido, "   "));
    }

    [Fact]
    public void Emisor_ConLosMismosDatosSonIguales()
    {
        var a = new Emisor(Rfc.Crear("AAA010101AAA")!, "Empresa de Prueba");
        var b = new Emisor(Rfc.Crear(" aaa010101aaa ")!, "Empresa de Prueba");

        Assert.Equal(a, b);
    }
}