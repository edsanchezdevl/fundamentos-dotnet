namespace Cfdi.Dominio;

public sealed record Receptor
{
    public Rfc Rfc { get; private set; }
    public string Nombre { get; private set; }
    public string UsoCfdi { get; private set; }

    public Receptor(Rfc rfc, string nombre, string usoCfdi)
    {
        ArgumentNullException.ThrowIfNull(rfc);
        if(string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre no puede ser vacío", nameof(nombre));
        if(string.IsNullOrWhiteSpace(usoCfdi)) throw new ArgumentException("El usoCfdi no puede ser vacío", nameof(usoCfdi));
        Rfc = rfc;
        Nombre = nombre;
        UsoCfdi = usoCfdi;
    }
}