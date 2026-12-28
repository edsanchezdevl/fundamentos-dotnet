namespace Cfdi.Dominio;

public sealed record Emisor
{
    public Rfc Rfc { get; private set; }
    public string Nombre { get; private set; }

    public Emisor(Rfc rfc, string nombre)
    {
        ArgumentNullException.ThrowIfNull(rfc);
        if(string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre no puede ser vacía", nameof(nombre));
        Rfc = rfc;
        Nombre = nombre;
    }
}