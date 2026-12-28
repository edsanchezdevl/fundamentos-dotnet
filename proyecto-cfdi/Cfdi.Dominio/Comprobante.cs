using System.Diagnostics.Contracts;

namespace Cfdi.Dominio;

public enum EstatusCfdi { Vigente = 1, Cancelado = 2 }

public sealed class Comprobante
{
    public string Folio { get; }
    public Emisor Emisor { get; }
    public Receptor Receptor { get; }
    public EstatusCfdi Estatus { get; private set; }
    private readonly List<Concepto> _conceptos = new();
    public IReadOnlyList<Concepto> Conceptos => _conceptos.AsReadOnly();
    
    public Comprobante(string folio, Emisor emisor, Receptor receptor)
    {
        if(string.IsNullOrWhiteSpace(folio)) throw new ArgumentException("El folio no puede ser vacío", nameof(folio));
        ArgumentNullException.ThrowIfNull(emisor);
        ArgumentNullException.ThrowIfNull(receptor);

        Folio = folio;
        Emisor = emisor;
        Receptor = receptor;
        Estatus = EstatusCfdi.Vigente;
    }

    public void Cancelar()
    {
        if(Estatus != EstatusCfdi.Vigente) throw new InvalidOperationException("Solo se puede cancelar un comprobante vigente.");
        Estatus = EstatusCfdi.Cancelado;
    }

    public void AgregarConcepto(Concepto concepto)
    {
        ArgumentNullException.ThrowIfNull(concepto);
        if(Estatus == EstatusCfdi.Cancelado) throw new InvalidOperationException("Solo se puede agregar conceptos a comprobantes vigentes.");
        _conceptos.Add(concepto);
    }

    public Importe CalcularSubtotal()
    {
        if(_conceptos.Count <= 0) throw new InvalidOperationException("Solo se puede calcular el subtotal a comprobantes con al menos un concepto");

        var subtotal = new Importe(0m, _conceptos[0].PrecioUnitario.Moneda);

        foreach (var c in _conceptos)
            subtotal = subtotal.Sumar(c.CalcularImporte());

        return subtotal;
    }

    public Importe CalcularTotal()
    {
        var total = CalcularSubtotal();
        foreach (var c in _conceptos)
            total = total.Sumar(c.CalcularImporte().Desglosar().Iva);

        return total;
    }
}