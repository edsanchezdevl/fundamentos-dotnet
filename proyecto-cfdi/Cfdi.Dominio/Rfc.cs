namespace Cfdi.Dominio;

public enum TipoPersona { Moral = 1, Fisica = 2 }

public readonly record struct Rfc(string Valor)
{
    // 1. Limpia el texto: sin espacios a los lados y en mayúsculas.
    //    Si queda de 12 o 13 caracteres, entrega el Rfc y regresa true.
    //    Si viene null o con otro largo, entrega default y regresa false.
    //    No debe lanzar excepciones.
    public static bool TryCrear(string? texto, out Rfc rfc)
    {

        if (texto is null) { rfc = new Rfc(); return false; }
        texto = texto?.Trim();

        if (texto?.Length < 12 || texto?.Length > 13)
        {
            rfc = new Rfc();
            return false;
        }

        rfc = new Rfc(texto?.ToUpper());
        return true;
    }

    // 2. 12 caracteres es persona moral y 13 es persona física.
    public TipoPersona ObtenerTipo()
    {
        //NOTE: Para está función, creo que lo mejor es evaluar que el dato que envían corresponda a un Rfc
        // pero se tendría que modificar la función con la finalidad de que retorne un valor por default indicando que no es un rfc
        //string rfc = null;
        //if(!Rfc.TryCrear(Valor, out _))
        if (Valor.Length == 12) return TipoPersona.Moral;
        else return TipoPersona.Fisica;
    }
}