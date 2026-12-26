void Cambiar(Carro c)
{
    c.Llanta = "G";
    c = new Carro();
    c.Llanta = "Z";
}

var mazda = new Carro();
Cambiar(mazda);
Console.Write(mazda.Llanta);

class Carro { public string Llanta = "F"; }