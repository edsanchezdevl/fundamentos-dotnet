namespace Cfdi.Dominio;
public sealed record  Concepto
{
    public string Descripcion { get; }
    public decimal Cantidad { get; }
    public Importe PrecioUnitario { get; }

    
    public Concepto(string descripcion, decimal cantidad, Importe precioUnitario)
    {
        if(string.IsNullOrWhiteSpace(descripcion)) throw new ArgumentException("La descripción no puede ser vacía", nameof(descripcion));
        if(cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor a cero");

        Descripcion = descripcion;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }

    public Importe CalcularImporte()
    {
        var monto = Cantidad * PrecioUnitario.Monto;
        return new Importe(monto, PrecioUnitario.Moneda).Redondear();
    }
    
}