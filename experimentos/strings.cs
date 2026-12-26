using System.Text;

const int Lineas = 10_000;

Medir("Con +=", () =>
{
    var texto = "";
    for (int i = 0; i < Lineas; i++) texto += "A1|100.00\n";
});

Medir("Con StringBuilder", () =>
{
    var sb = new StringBuilder();
    for (int i = 0; i < Lineas; i++) sb.Append("A1|100.00\n");
    var texto = sb.ToString();
});

void Medir(string nombre, Action accion)
{
    long antes = GC.GetAllocatedBytesForCurrentThread();
    accion();
    long usados = GC.GetAllocatedBytesForCurrentThread() - antes;
    Console.WriteLine($"{nombre}: {usados / 1024.0 / 1024.0:N1} MB");
}
