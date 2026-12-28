namespace Cfdi.Dominio;

// 1. Corrige este enum.
//    Una moneda que nadie asignó no debe quedar como MXN.
public enum Moneda { MXN = 1, USD = 2, EUR = 3 }

public readonly record struct Importe(decimal Monto, Moneda Moneda)
{
    // 2. Regresa un importe nuevo con la suma de los dos.
    //    Si las monedas son distintas, lanza InvalidOperationException.
    public Importe Sumar(Importe otro)
    {
        if (Moneda != otro.Moneda) throw new InvalidOperationException($"No se puede sumar {Moneda} con {otro.Moneda}.");

        return new Importe(Monto + otro.Monto, otro.Moneda);
    }

    // 3. Regresa el importe con 2 decimales.
    //    0.125 debe quedar en 0.13.
    public Importe Redondear()
    {
        return new Importe(Math.Round(Monto, 2, MidpointRounding.AwayFromZero), Moneda);
    }

    // 4. Resta el descuento. Si no hay descuento, el monto queda igual.
    public Importe AplicarDescuento(decimal? descuento)
    {
        return new Importe(Monto - (descuento ?? 0), Moneda);
    }

    // 5. Regresa el IVA del 16 por ciento y el total, los dos redondeados.
    public (Importe Iva, Importe Total) Desglosar()
    {
        var iva = new Importe(Monto * 0.16m, Moneda).Redondear();
        var total = Sumar(iva).Redondear();
        return (iva, total);
    }
}