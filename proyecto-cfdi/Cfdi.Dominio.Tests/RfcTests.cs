using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class RfcTests
{
    [Fact]
    public void TryCrear_LimpiaElTexto()
    {
        var seCreo = Rfc.TryCrear(" xaxx010101000 ", out var rfc);

        Assert.True(seCreo);
        Assert.Equal("XAXX010101000", rfc.Valor);
    }

    [Fact]
    public void TryCrear_ConNullRegresaFalse()
    {
        var seCreo = Rfc.TryCrear(null, out var rfc);

        Assert.False(seCreo);
        Assert.Equal(default(Rfc), rfc);
    }

    [Fact]
    public void TryCrear_ConLargoIncorrectoRegresaFalse()
    {
        Assert.False(Rfc.TryCrear("AAA010101AA", out _));
        Assert.False(Rfc.TryCrear("XAXX0101010001", out _));
        Assert.False(Rfc.TryCrear("   ", out _));
    }

    [Fact]
    public void TryCrear_ElMismoRfcEscritoDistintoEsIgual()
    {
        Rfc.TryCrear("aaa010101aaa", out var a);
        Rfc.TryCrear(" AAA010101AAA", out var b);

        Assert.Equal("AAA010101AAA", a.Valor);
        Assert.Equal(a, b);
    }

    [Fact]
    public void ObtenerTipo_DoceCaracteresEsMoral()
    {
        var rfc = new Rfc("AAA010101AAA");

        Assert.Equal(TipoPersona.Moral, rfc.ObtenerTipo());
    }

    [Fact]
    public void ObtenerTipo_TreceCaracteresEsFisica()
    {
        var rfc = new Rfc("XAXX010101000");

        Assert.Equal(TipoPersona.Fisica, rfc.ObtenerTipo());
    }
}