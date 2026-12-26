# Módulo 1. Tipos y memoria

[Volver al plan](../README.md) | [Recorridos interactivos](../interactivos/index.html) | [Glosario](../glosario.md)

Los recorridos son archivos HTML. GitHub muestra su código, no la página. Hay que abrirlos en el navegador.

## Las dos preguntas que resuelven casi todo

1. ¿Qué tipo es cada cosa?
2. ¿Esto cambia mi variable, o cambia una copia o crea algo nuevo?

---

## 1. Valor y referencia

Recorrido: [tema-01-valor-y-referencia.html](../interactivos/tema-01-valor-y-referencia.html)

Todo parte de qué guarda la variable.

- **Tipo por valor:** guarda el dato. `int`, `decimal`, `bool`, `struct`, `enum`.
- **Tipo por referencia:** guarda una dirección. `class`, `string`, arreglos, `List`.

El `=` siempre copia lo que hay en la variable. Con un `struct` copia el dato. Con una `class` copia la dirección, y las dos variables llegan al mismo objeto.

```csharp
class Punto { public int X; }

var a = new Punto { X = 1 };
var b = a;            // copia la dirección
b.X = 5;              // cambia el único objeto que hay
Console.Write(a.X);   // 5. Si Punto fuera struct, imprime 1
```

**Modificar no es reasignar:**

```csharp
b.X = 5;                    // modifica el objeto, a también lo ve
b = new Punto { X = 9 };    // b apunta a otro objeto, a no se entera
```

**Llamar a un método también es hacer un `=`.** Al llamar `Procesar(cliente)`, C# hace por dentro `Cliente c = cliente;`.

**Truco:** con clases, contar los `new`. Dos `new` son dos objetos. Si no hay `new`, no hay objeto nuevo.

**Copia superficial y copia profunda:** `new List<Factura>(originales)` crea otra lista con las mismas facturas. Si quiero facturas independientes, tengo que duplicar cada una.

**En Python y JavaScript** los objetos y las listas se comportan como las clases de C#.

Ejercicio: [Tema01.cs](../ejercicios/Modulo01/Tema01.cs)

---

## 2. Stack y heap

Recorrido: [tema-02-stack-y-heap.html](../interactivos/tema-02-stack-y-heap.html)

| | Stack | Heap |
|---|---|---|
| **Qué guarda** | Variables locales y parámetros | Objetos de una `class`, arreglos y strings |
| **Cómo se limpia** | Solo, al terminar el método | Lo limpia el garbage collector |
| **Qué pasa si se llena** | `StackOverflowException` | `OutOfMemoryException` |

**Un `struct` vive donde vive quien lo contiene.** Si es variable local, en el stack. Si es campo de una clase o elemento de un arreglo, en el heap.

**Un arreglo siempre es tipo por referencia**, aunque guarde `int` o `struct`.

**El garbage collector no limpia al instante.** Cuando nadie apunta a un objeto, queda como candidato. Se libera después, cuando el garbage collector decide pasar.

**Una lista `static` que solo crece llena la memoria.** El garbage collector no toca esos objetos porque la lista los sigue apuntando. Se arregla sacándolos de la lista.

Experimentos: [memoria.cs](../experimentos/memoria.cs) y [pila.cs](../experimentos/pila.cs)

---

## 3. Boxing y unboxing

Recorrido: [tema-03-boxing.html](../interactivos/tema-03-boxing.html) | Práctica: [practica-boxing.html](../interactivos/practica-boxing.html)

- **Boxing:** un tipo por valor entra a un `object`. Se crea una caja en el heap y el dato se copia adentro.
- **Unboxing:** se saca el dato de la caja. Necesita el cast.

```csharp
int n = 5;
object caja = n;       // boxing
int m = (int)caja;     // unboxing
```

**Regla:** solo hay boxing si a la derecha hay un tipo por valor y a la izquierda un `object`. Un `string` que pasa a `object` no necesita caja, porque ya es tipo por referencia.

**Solo se puede sacar el tipo exacto que se metió:**

```csharp
long x = (long)caja;        // truena con InvalidCastException
long y = (long)(int)caja;   // bien
```

**Caso real:** `SCOPE_IDENTITY()` regresa un `decimal`.

```csharp
int id = (int)(decimal)cmd.ExecuteScalar();
```

**Cuánto cuesta:** guardar 1,000,000 de enteros pidió 30 MB con `ArrayList` y 3 MB con `List<int>`.

Experimento: [boxing.cs](../experimentos/boxing.cs)

---

## 4. `ref`, `out` e `in`

Recorrido: [tema-04-ref.html](../interactivos/tema-04-ref.html)

Sin `ref`, el método trabaja con una copia de mi variable. Con `ref`, trabaja con mi variable.

| Dentro del método, con una clase | Sin `ref` | Con `ref` |
|---|---|---|
| Cambiar un dato: `c.Nombre = ...` | Se ve afuera | Se ve afuera |
| Reemplazar: `c = new ...` | No se ve afuera | Sí se ve afuera |

| | Para qué sirve | Regla |
|---|---|---|
| `ref` | Leer y cambiar la variable de quien llama | Debe tener valor antes de llamar |
| `out` | Entregar un resultado | El método debe asignarla antes de terminar |
| `in` | Evitar copiar un `struct` grande | El método no la puede reasignar |

`ref` también se escribe en la llamada: `Sumar(ref cuenta)`.

**No confundir:**

- **Tipo por referencia:** qué guarda la variable. Una dirección.
- **Pasar por referencia:** cómo la recibe el método. Sin copia, con `ref`, `out` o `in`.

Muchas veces no hace falta `ref`. Basta con regresar el valor:

```csharp
errores = RegistrarError("A1", errores);
```

---

## 5. Strings e inmutabilidad

Recorrido: [tema-05-strings.html](../interactivos/tema-05-strings.html)

Un string nunca cambia. `Trim()`, `ToUpper()` y `Replace()` regresan otro string. Si no lo guardo, se pierde.

```csharp
rfc.Trim();                   // no sirve de nada
rfc = rfc.Trim().ToUpper();   // bien
```

Para armar texto en un ciclo grande va `StringBuilder`. Con 10,000 líneas cortas, `+=` pidió 954 MB en total y `StringBuilder` 0.4 MB.

Experimento: [strings.cs](../experimentos/strings.cs)

---

## 6. `decimal` o `double`

Control: [tema-06-decimal-double.html](../interactivos/tema-06-decimal-double.html)

Si es dinero, `decimal`. `double` guarda en base 2 y no puede escribir 0.10 exacto.

| Escribo | Tipo |
|---|---|
| `16` | `int` |
| `16.0` | `double` |
| `16m` | `decimal` |

**`int` entre `int` da `int`.** Tira los decimales y no avisa:

```csharp
decimal iva = 1000m * (16 / 100);    // 0
decimal iva = 1000m * (16m / 100);   // 160
```

**Al redondear, escribir los decimales y el modo:**

```csharp
Math.Round(0.125m, 2);                                  // 0.12
Math.Round(0.125m, 2, MidpointRounding.AwayFromZero);   // 0.13
```

---

## 7. Nullables

Control: [tema-07-nullables.html](../interactivos/tema-07-nullables.html)

`null` es no apuntar a nada. Con `decimal?` un número también puede no tener valor.

En un CFDI, descuento en 0 es que viene y vale cero. Descuento en `null` es que no viene.

| Operador | Qué hace |
|---|---|
| `?.` | Si no es `null`, sigue |
| `??` | Si es `null`, da otro valor. No cambia la variable |
| `??=` | Si es `null`, le asigna un valor a la variable |

**Con operaciones, usar paréntesis:**

```csharp
subtotal - descuento ?? 0m      // 0, porque primero resta y da null
subtotal - (descuento ?? 0m)    // 1000
```

---

## 8. `struct`, `enum` y tuplas

Control: [tema-08-enum.html](../interactivos/tema-08-enum.html)

| Necesito | Uso |
|---|---|
| Un valor pequeño que no cambia | `readonly record struct` |
| Una opción de una lista fija | `enum` |
| Regresar 2 o 3 datos juntos | Tupla |
| Todo lo demás | `class` o `record` |

**Un `enum` por dentro es un número.** Si nadie le asigna valor, vale 0. Al imprimirlo, si el número tiene nombre sale el nombre. Si no, sale el número.

```csharp
enum Turno { Matutino, Vespertino }          // sin asignar imprime Matutino
enum Area { Ventas = 10, Soporte = 20 }      // sin asignar imprime 0
```

Por eso conviene empezar en 1, o poner un valor inicial, o usar `required`.

---

## Proyecto

- [Importe.cs](../proyecto-cfdi/Cfdi.Dominio/Importe.cs): monto con moneda, suma, redondeo, descuento e IVA.
- [Rfc.cs](../proyecto-cfdi/Cfdi.Dominio/Rfc.cs): limpia el texto, valida el largo y dice el tipo de persona.

**Lo que aprendí:** mi `Desglosar` pasaba todas las pruebas y tenía un error. Redondeaba el IVA a pesos cerrados. Las pruebas solo usaban 1000 y ahí no se notaba. Que las pruebas pasen no significa que el código esté bien.

**Pendiente para el Módulo 2:** hoy se puede crear un RFC inválido con `new Rfc("hola")`. `ObtenerTipo` dice que es persona física. Hay que lograr que un `Rfc` inválido no pueda existir.

---

## Examen

| Vuelta | Resultado |
|---|---|
| Primera | 4.5 de 10 |
| Segunda, solo lo que fallé | Aprobada |

Para repetirlo: [examen-modulo-01.html](../interactivos/examen-modulo-01.html)

### Lo que más me costó

- Boxing. Contaba el paso de `string` a `object`, y ahí no hay.
- `enum`. Olvidaba que se imprime el nombre cuando el número lo tiene.
- `ref` con arreglos. Lo entendí con el dibujo de las cajas.

### Repaso rápido

<details>
<summary>¿Por qué <code>AplicarDescuento</code> puede ser <code>void</code> y <code>SumarIva</code> no?</summary>

`AplicarDescuento` recibe una copia de la dirección y modifica la factura original. `SumarIva` recibe una copia del dato. Si no la regresa, el cambio se pierde.

</details>

<details>
<summary>¿Por qué un método que se llama a sí mismo sin parar truena?</summary>

Cada llamada pone un bloque en el stack. Ninguna termina, así que ningún bloque se quita. El stack se llena.

</details>

<details>
<summary>¿Un tipo por valor se puede pasar por referencia?</summary>

Sí. `Subir(ref precio)` con un `decimal`. Son dos cosas independientes.

</details>
