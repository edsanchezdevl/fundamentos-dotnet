using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class ReceptorTests
{
    // El ! le dice al compilador que aquí no es null. Es un RFC de prueba válido.
    private static readonly Rfc RfcValido = Rfc.Crear("XAXX010101000")!;

    [Fact]
    public void Receptor_GuardaSusDatos()
    {
        var receptor = new Receptor(RfcValido, "Empresa de Prueba", "G03");

        Assert.Equal(RfcValido, receptor.Rfc);
        Assert.Equal("Empresa de Prueba", receptor.Nombre);
        Assert.Equal("G03", receptor.UsoCfdi);
    }

    [Fact]
    public void Receptor_SinRfcLanzaExcepcion()
    {
        Assert.Throws<ArgumentNullException>(() => new Receptor(null!, "Empresa de Prueba", "G03"));
    }

    [Fact]
    public void Receptor_SinNombreLanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new Receptor(RfcValido, "   ", "G03"));
    }

    [Fact]
    public void Receptor_SinUsoCfdiLanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new Receptor(RfcValido, "Empresa de Prueba", ""));
    }

    [Fact]
    public void Receptor_ConLosMismosDatosSonIguales()
    {
        var a = new Receptor(Rfc.Crear("XAXX010101000")!, "Empresa de Prueba", "G03");
        var b = new Receptor(Rfc.Crear(" xaxx010101000 ")!, "Empresa de Prueba", "G03");

        Assert.Equal(a, b);
    }
}