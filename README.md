# Fundamentos de programación con .NET

Soy desarrollador backend con más de 10 años de experiencia. En este repo refuerzo mis bases desde cero. Quiero entender cómo y por qué funciona lo que uso todos los días.

- **Lenguaje principal:** C# con .NET 10
- **Para comparar:** Python y JavaScript/TypeScript
- **Ritmo:** 4 a 5 horas por semana
- **Duración estimada:** 24 semanas
- **Inicio:** diciembre 2026

## Ruta

```mermaid
flowchart LR
    A["A. Cimientos<br/>Módulos 0 y 1"] --> B["B. POO<br/>Módulos 2 y 3"]
    B --> C["C. C# a fondo<br/>Módulos 4 a 7"]
    C --> D["D. Recursos<br/>Módulos 8 a 10"]
    D --> E["E. Diseño<br/>Módulos 11 a 13"]
```

## Avance

| Módulo | Tema                                             | Semanas | Estado    |        Examen         |
| :----: | ------------------------------------------------ | :-----: | --------- | :-------------------: |
|   0    | [Arranque y diagnóstico](modulos/00-arranque.md) |    1    | Terminado |       No aplica       |
|   1    | [Tipos y memoria](modulos/01-tipos-y-memoria.md) |    2    | Terminado | Aprobado en 2a vuelta |
|   2    | [Clases y objetos](modulos/02-clases-y-objetos.md) |    2    | Terminado | Aprobado en 2a vuelta |
|   3    | Herencia y polimorfismo                          |    2    | Sigue     |           -           |
|   4    | Genéricos                                        |    1    | Pendiente |           -           |
|   5    | Delegados y lambdas                              |    1    | Pendiente |           -           |
|   6    | Colecciones                                      |    2    | Pendiente |           -           |
|   7    | LINQ                                             |    2    | Pendiente |           -           |
|   8    | Errores y ciclo de vida                          |    1    | Pendiente |           -           |
|   9    | Streams y documentos                             |    2    | Pendiente |           -           |
|   10   | Async y concurrencia                             |    2    | Pendiente |           -           |
|   11   | Inyección de dependencias                        |    2    | Pendiente |           -           |
|   12   | SOLID, patrones y pruebas                        |    2    | Pendiente |           -           |
|   13   | Cierre                                           |    2    | Pendiente |           -           |

## Cómo estudio cada tema

1. Qué problema resuelve y cómo funciona por dentro.
2. Código mínimo y errores comunes.
3. Comparación con Python o JS/TS, solo si aporta.
4. Preguntas de "¿qué imprime este código y por qué?".
5. Ejercicio con pruebas en xUnit.
6. Explicación con mis palabras.
7. Recurso interactivo en HTML para ver el tema paso a paso.

## Reglas

- Paso de módulo con 80% o más en el examen.
- Si saco menos, repaso solo lo que fallé y repito esas preguntas.
- Cada examen trae preguntas de módulos anteriores.
- En los ejercicios pido pistas primero. La solución es el último recurso.
- Todos los CFDI de este repo son ficticios.
- Aquí no va código de mi trabajo.

---

## Bloque A. Cimientos

<details>
<summary><b>Módulo 0. Arranque</b></summary>

- [x] Diagnóstico
- [x] Crear el repo y su estructura
- [x] Crear la solución de .NET
- [x] Primera prueba con xUnit

</details>

<details>
<summary><b>Módulo 1. Tipos y memoria</b></summary>

- [x] Tipos por valor y por referencia
- [x] Stack y heap
- [x] Boxing y unboxing
- [x] Paso de parámetros: `ref`, `out`, `in`
- [x] Strings e inmutabilidad
- [x] Tipos numéricos: cuándo usar `decimal` y cuándo `double`
- [x] Nullables
- [x] `struct`, `enum` y tuplas
- [x] **Proyecto:** modelar importe, RFC y moneda
- [x] **Examen**

</details>

## Bloque B. POO

<details>
<summary><b>Módulo 2. Clases y objetos</b></summary>

- [x] Clase, objeto y estado
- [x] Encapsulamiento y modificadores de acceso
- [x] Constructores, campos y propiedades
- [x] `static`: miembros y clases
- [x] `sealed` y `partial`
- [x] `record` y clases inmutables
- [x] Igualdad: `Equals`, `==` y `GetHashCode`
- [x] **Proyecto:** `Comprobante`, `Emisor`, `Receptor` y `Concepto`
- [x] **Examen**

</details>

<details>
<summary><b>Módulo 3. Herencia y polimorfismo</b></summary>

- [ ] Herencia y `base`
- [ ] `virtual` y `override`
- [ ] `new` como modificador
- [ ] Clases y miembros `abstract`
- [ ] Interfaces
- [ ] Interfaz o clase abstracta: cuándo usar cada una
- [ ] Casting, `is`, `as` y pattern matching
- [ ] Composición o herencia
- [ ] **Proyecto:** ingreso, egreso y pago con reglas distintas
- [ ] **Examen**

</details>

## Bloque C. C# a fondo

<details>
<summary><b>Módulo 4. Genéricos</b></summary>

- [ ] Qué problema resuelve `<T>`
- [ ] Clases, métodos e interfaces genéricas
- [ ] Restricciones: `where T : class`, `struct`, `new()`, interfaz
- [ ] Covarianza y contravarianza
- [ ] **Proyecto:** repositorio genérico en memoria
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 5. Delegados y lambdas</b></summary>

- [ ] Qué es un delegado
- [ ] `Func`, `Action` y `Predicate`
- [ ] Lambdas y el operador `=>`
- [ ] Closures
- [ ] Eventos
- [ ] Métodos de extensión
- [ ] **Proyecto:** validaciones configurables
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 6. Colecciones</b></summary>

- [ ] Arreglos
- [ ] `List<T>` por dentro
- [ ] `Dictionary` y hash codes
- [ ] `HashSet`, `Queue` y `Stack`
- [ ] Colecciones inmutables y de solo lectura
- [ ] Big O: cómo elegir la colección
- [ ] **Proyecto:** catálogos y búsqueda por UUID
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 7. LINQ</b></summary>

- [ ] `IEnumerable`, `IEnumerator` y `yield`
- [ ] `Where` y `Select`
- [ ] `GroupBy`, `Join` y `SelectMany`
- [ ] Ejecución diferida
- [ ] `IEnumerable` e `IQueryable`
- [ ] Escribir mi propio `Where`
- [ ] **Proyecto:** reportes por cliente y por mes
- [ ] **Examen**

</details>

## Bloque D. Recursos

<details>
<summary><b>Módulo 8. Errores y ciclo de vida</b></summary>

- [ ] Excepciones: cuándo lanzar y cuándo atrapar
- [ ] `throw` y `throw ex`
- [ ] Excepciones propias
- [ ] Garbage collector y generaciones
- [ ] `IDisposable` y `using`
- [ ] **Proyecto:** manejo de CFDI inválidos
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 9. Streams y documentos</b></summary>

- [ ] Bytes, texto y encoding
- [ ] Qué es un `Stream`
- [ ] `Position`, `Seek` y `Flush`
- [ ] Buffers
- [ ] `FileStream` y `MemoryStream`
- [ ] `StreamReader` y `StreamWriter`
- [ ] Archivos y rutas: `File`, `Directory`, `Path`
- [ ] Streams encadenados y compresión
- [ ] JSON con `System.Text.Json`
- [ ] XML con `XDocument` y `XmlReader`
- [ ] **Proyecto:** leer XML y ZIP grandes sin cargarlos completos en memoria
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 10. Async y concurrencia</b></summary>

- [ ] Hilos y thread pool
- [ ] `Task` y `Task<T>`
- [ ] Qué hace `async/await` por dentro
- [ ] `CancellationToken`
- [ ] Concurrencia y paralelismo
- [ ] Condiciones de carrera, `lock` y `SemaphoreSlim`
- [ ] Deadlocks
- [ ] Comparación con el event loop de JavaScript
- [ ] **Proyecto:** procesar muchos archivos en paralelo
- [ ] **Examen**

</details>

## Bloque E. Diseño

<details>
<summary><b>Módulo 11. Inyección de dependencias</b></summary>

- [ ] Acoplamiento e inversión de dependencias
- [ ] DI a mano, sin librerías
- [ ] Reflection y atributos
- [ ] Hacer mi propio contenedor básico
- [ ] El contenedor de .NET
- [ ] `Singleton`, `Scoped` y `Transient`
- [ ] Errores comunes: un `Scoped` dentro de un `Singleton`
- [ ] Quién libera los objetos `IDisposable`
- [ ] **Proyecto:** conectar todo con DI
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 12. SOLID, patrones y pruebas</b></summary>

- [ ] SOLID con ejemplos del proyecto
- [ ] Strategy y Factory
- [ ] Decorator
- [ ] Repository
- [ ] Pruebas unitarias y mocks
- [ ] Cuándo no usar un patrón
- [ ] **Proyecto:** refactorizar lo anterior
- [ ] **Examen**

</details>

<details>
<summary><b>Módulo 13. Cierre</b></summary>

- [ ] Terminar y documentar el proyecto
- [ ] Examen final
- [ ] Simulacro de entrevista
- [ ] Repetir el diagnóstico y comparar resultados

</details>

---

## Proyecto: procesador de CFDI

Es una aplicación de consola que crece con cada módulo. Al final debe poder:

- Leer CFDI en XML desde carpetas y archivos ZIP.
- Validarlos con reglas configurables.
- Procesar muchos archivos en paralelo.
- Generar reportes por cliente y por mes.

## Estructura del repo

```text
fundamentos-dotnet/
├── README.md              plan y avance
├── modulos/               un .md por módulo
├── interactivos/          recorridos y exámenes en HTML
├── ejercicios/            código y pruebas por módulo
├── experimentos/          archivos .cs sueltos para probar ideas
├── proyecto-cfdi/         proyecto que va creciendo
├── glosario.md            conceptos con mis palabras
└── prompt-continuidad.md  para seguir el curso en otro chat
```

[Ver los recursos interactivos](https://edsanchezdevl.github.io/fundamentos-dotnet/interactivos/)
