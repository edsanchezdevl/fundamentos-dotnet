Mostrar("Al iniciar");
Crear();
Mostrar("Al terminar Crear");
GC.Collect();
Mostrar("Después del GC");

void Crear()
{
    var recibos = new Recibo[10_000];
    for (int i = 0; i < recibos.Length; i++)
        recibos[i] = new Recibo();
}

void Mostrar(string momento) =>
    Console.WriteLine($"{momento}: {GC.GetTotalMemory(false) / 1024} KB");

struct Importe { public decimal Monto; }
class Recibo { public Importe Total; }
