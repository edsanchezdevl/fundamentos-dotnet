using System.Collections;

const int Total = 1_000_000;

Medir("ArrayList", () =>
{
    var lista = new ArrayList(Total);
    for (int i = 0; i < Total; i++) lista.Add(i);
});

Medir("List<int>", () =>
{
    var lista = new List<int>(Total);
    for (int i = 0; i < Total; i++) lista.Add(i);
});

void Medir(string nombre, Action accion)
{
    long antes = GC.GetAllocatedBytesForCurrentThread();
    accion();
    long usados = GC.GetAllocatedBytesForCurrentThread() - antes;
    Console.WriteLine($"{nombre}: {usados / 1024 / 1024} MB");
}
