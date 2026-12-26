# Módulo 0. Arranque

[Volver al plan](../README.md)

## Qué hice

- Contesté un diagnóstico de 17 preguntas, sin buscar y sin compilar.
- Creé la solución de .NET.
- Corrí mis primeras pruebas con xUnit.

## Resultado del diagnóstico

De las 14 preguntas cerradas tuve 3 correctas y media.

| Resultado | Preguntas | Temas |
|---|---|---|
| Bien | 2, 5 y 9 | Strings, interfaces, LINQ |
| A medias | 1 | `struct` y `class` |
| Mal | 11, 12, 13 y 14 | Streams, `await`, `Scoped` y `Transient` |
| No sabía | 3, 4, 6, 7, 8 y 10 | `sealed`, `override`, `where T`, closures, `HashSet`, `throw` |

De las tres abiertas, no supe explicar polimorfismo ni streams. En DI entendía a medias el ciclo de vida, pero la confundía con el manejo de hilos.

## Ideas que tenía mal

- **`await` bloquea el hilo.** No. Lo deja libre mientras espera.
- **`Scoped` crea 2 instancias y `Transient` una.** Es al revés. `Scoped` da una por request. `Transient` da una cada vez que se pide.
- **La DI sirve para manejar hilos.** No. Sirve para que una clase reciba sus dependencias y no las construya.

En el Módulo 13 repito este diagnóstico para comparar.

## Crear un proyecto con pruebas

```powershell
dotnet new sln -n Fundamentos
dotnet new classlib -o ejercicios/Modulo01
dotnet new xunit -o ejercicios/Modulo01.Tests
dotnet sln add ejercicios/Modulo01 ejercicios/Modulo01.Tests
dotnet add ejercicios/Modulo01.Tests reference ejercicios/Modulo01
dotnet test
```

## Un error que me encontré

Puse un archivo de prueba, `experimento.cs`, dentro de `ejercicios/Modulo01`. La compilación falló con CS8805.

.NET compila todos los `.cs` que estén en la carpeta del proyecto. Mi archivo tenía código suelto, y eso solo se permite en un ejecutable. Ese proyecto es una biblioteca.

Desde entonces los archivos sueltos van en `experimentos/` y se corren así:

```powershell
dotnet run .\experimentos\memoria.cs
```
