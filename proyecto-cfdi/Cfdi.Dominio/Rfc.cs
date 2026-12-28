namespace Cfdi.Dominio;

public enum TipoPersona { Moral = 1, Fisica = 2 }

public sealed record Rfc
{
    public string Valor { get; private set;}

    private Rfc(string valor)
    {
        Valor = valor;
    }

    public static Rfc? Crear(string? texto)
    {
        if(texto is null) return null;
        var limpio = texto.Trim().ToUpper();
        if(limpio.Length < 12 || limpio.Length > 13) return null;
        return new Rfc(limpio);
    }

    // 2. 12 caracteres es persona moral y 13 es persona física.
    public TipoPersona ObtenerTipo()
    {
        if (Valor.Length == 12) return TipoPersona.Moral;
        else return TipoPersona.Fisica;
    }
}