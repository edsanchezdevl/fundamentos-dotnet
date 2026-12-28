Console.WriteLine(Rfc.Crear(" xaxx010101000 ")?.Valor);
Console.WriteLine(Rfc.Crear(null) is null);
Console.WriteLine(Rfc.Crear("hola") is null);

class Rfc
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
}