namespace Modulo01;

public class Factura
{
    public string Folio { get; set; } = "";
    public decimal Total { get; set; }
}

public struct Importe
{
    public decimal Monto;
}

public static class Tema01
{
    // 1. Aplica el descuento a la factura que recibes.
    //    Quien llamó al método debe ver el nuevo total.
    //    Ejemplo: total 1000 con 10 por ciento queda en 900.
    public static void AplicarDescuento(Factura factura, decimal porcentaje)
    {
        factura.Total -= factura.Total * (porcentaje / 100m);
    }

    // 2. Regresa otra factura con los mismos datos.
    //    Si cambio la copia, la original no debe cambiar.
    public static Factura Duplicar(Factura original)
    {
        var copia = new Factura { Folio = original.Folio, Total = original.Total };
        return copia;
    }

    // 3. Regresa el importe con 16 por ciento de IVA.
    //    Importe es un struct. Piensa por qué este método regresa un valor
    //    y AplicarDescuento no lo necesita.
    public static Importe SumarIva(Importe importe)
    {
        importe.Monto += importe.Monto * (16m / 100m);
        return importe;
    }

    // 4. Reto. Regresa una copia de la lista.
    //    Si cambio una factura de la copia, la original no debe cambiar.
    public static List<Factura> DuplicarLista(List<Factura> originales)
    {
        var copia = originales;
        copia = new List<Factura>();

        foreach (var f in originales)
            copia.Add(Duplicar(f));

        return copia;
    }
}
