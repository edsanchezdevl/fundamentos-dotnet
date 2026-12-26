Llamar(1);

void Llamar(int n)
{
    if (n % 1000 == 0) Console.WriteLine($"Bloques apilados: {n}");
    Llamar(n + 1);
}
