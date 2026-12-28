using Cfdi.Dominio;

namespace Cfdi.Dominio.Tests;

public class RfcTests
{
    [Fact]
    public void Rfc_NoSePuedeCrearConNew()
    {
        // GetConstructors regresa solo los constructores públicos.
        Assert.Empty(typeof(Rfc).GetConstructors());
    }

    [Fact]
    public void Crear_LimpiaElTexto()
    {
        var rfc = Rfc.Crear(" xaxx010101000 ");

        Assert.Equal("XAXX010101000", rfc?.Valor);
    }

    [Fact]
    public void Crear_ConNullRegresaNull()
    {
        Assert.Null(Rfc.Crear(null));
    }

    [Fact]
    public void Crear_ConLargoIncorrectoRegresaNull()
    {
        Assert.Null(Rfc.Crear("hola"));
        Assert.Null(Rfc.Crear("AAA010101AA"));
        Assert.Null(Rfc.Crear("XAXX0101010001"));
    }

    [Fact]
    public void Crear_LosEspaciosNoCuentanParaElLargo()
    {
        // Son 12 caracteres contando los espacios.
        Assert.Null(Rfc.Crear("hola        "));
    }

    [Fact]
    public void ObtenerTipo_DoceCaracteresEsMoral()
    {
        var rfc = Rfc.Crear("AAA010101AAA");

        Assert.Equal(TipoPersona.Moral, rfc?.ObtenerTipo());
    }

    [Fact]
    public void ObtenerTipo_TreceCaracteresEsFisica()
    {
        var rfc = Rfc.Crear("XAXX010101000");

        Assert.Equal(TipoPersona.Fisica, rfc?.ObtenerTipo());
    }

        [Fact]
    public void Rfc_ConElMismoTextoSonIguales()
    {
        var a = Rfc.Crear("AAA010101AAA");
        var b = Rfc.Crear(" aaa010101aaa ");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Rfc_UnHashSetNoGuardaRepetidos()
    {
        var clientes = new HashSet<Rfc?>
        {
            Rfc.Crear("AAA010101AAA"),
            Rfc.Crear(" aaa010101aaa ")
        };

        Assert.Single(clientes);
    }
}