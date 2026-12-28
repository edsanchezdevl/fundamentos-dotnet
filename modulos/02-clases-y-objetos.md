# Módulo 2. Clases y objetos

[Volver al plan](../README.md) | [Recursos interactivos](https://edsanchezdevl.github.io/fundamentos-dotnet/interactivos/) | [Glosario](../glosario.md)

## Las dos ideas que resuelven casi todo

1. **¿De quién es el dato?** Normal: uno en cada objeto. `static`: uno solo, en la clase.
2. **¿Qué significa igual?** `class`: es el mismo objeto. `record`: trae los mismos datos.

---

## 1. Clase, objeto y estado

Recorrido: [m02-tema-01-clase-objeto.html](../interactivos/m02-tema-01-clase-objeto.html)

- **Clase:** la definición. Como el formato en blanco de una factura.
- **Objeto:** una factura ya llena. Se crea con `new`.
- **Estado:** los datos que trae un objeto en este momento.

Dos objetos de la misma clase comparten el formato, no los datos.

**`this` es el objeto que está antes del punto.** `a.Cancelar()` es como si por dentro fuera `Cancelar(a)`.

**La regla debe vivir junto al dato:**

```csharp
// La regla queda regada por todo el sistema
if (cfdi.Estatus == "Vigente")
    cfdi.Estatus = "Cancelado";

// El comprobante conoce su propia regla
cfdi.Cancelar();
```

A una clase con puros datos y sin reglas se le llama **modelo anémico**.

| La lógica necesita | Va en |
|---|---|
| Solo los datos del propio objeto | La clase |
| Algo de afuera: base de datos, SAT, correo | Un servicio |

---

## 2. Encapsulamiento

Control: [m02-tema-02-encapsulamiento.html](../interactivos/m02-tema-02-encapsulamiento.html)

Encapsular es que un objeto cuide su propio estado. Afuera le pueden pedir cosas, pero no lo pueden dejar en un estado inválido.

| Modificador | Quién lo ve |
|---|---|
| `public` | Todos |
| `private` | Solo la misma clase |
| `internal` | Solo el mismo proyecto |
| `protected` | La clase y las que heredan de ella |

**La combinación que más se usa es `{ get; private set; }`.** Todos leen, solo la clase cambia.

**Regla práctica:** empezar con lo más cerrado y abrir solo lo que haga falta.

**Una lista pública no está protegida, aunque solo tenga `get`.** Nadie la puede cambiar por otra, pero sí le pueden meter cosas:

```csharp
public List<Concepto> Conceptos { get; } = new();    // cualquiera puede hacer Add
```

Se resuelve con una lista privada y una versión de solo lectura:

```csharp
private readonly List<Concepto> _conceptos = new();
public IReadOnlyList<Concepto> Conceptos => _conceptos.AsReadOnly();
```

---

## 3. Constructores, campos y propiedades

Recorrido: [m02-tema-03-constructores.html](../interactivos/m02-tema-03-constructores.html) | Práctica: [m02-practica-arma-la-clase.html](../interactivos/m02-practica-arma-la-clase.html)

El trabajo del constructor es que el objeto **nazca válido, o no nazca**.

```csharp
public Factura(decimal total)
{
    if (total <= 0)
        throw new ArgumentOutOfRangeException(nameof(total));

    Total = total;
}
```

Si no escribo ninguno, C# me regala uno vacío. En una clase, en cuanto escribo el mío, ese regalo desaparece.

**Los paréntesis después del nombre también son un constructor, y es público:**

```csharp
public class Rfc      // clase normal
public class Rfc()    // ya trae un constructor público vacío
```

- **Campo:** una variable dentro del objeto. Normalmente es `private`.
- **Propiedad:** la puerta para leer o cambiar un dato.

| Escribo | Se puede asignar |
|---|---|
| `{ get; set; }` | Siempre, desde donde sea |
| `{ get; private set; }` | Siempre, pero solo dentro de la clase |
| `{ get; init; }` | Solo al crear el objeto |
| `{ get; }` | Solo en el constructor o con un valor inicial |

**Cuidado con el orden de los datos en las excepciones:**

```csharp
throw new ArgumentException("El mensaje", nameof(nombre));
throw new ArgumentOutOfRangeException(nameof(cantidad), "El mensaje");
```

### ¿Constructor público o método `Crear`?

| Un dato malo es | Uso | Ejemplo |
|---|---|---|
| Un error del programa | Constructor público que lanza excepción | `Concepto`, `Emisor` |
| Algo esperado, porque lo captura una persona | Constructor `private` y `Crear`, que regresa `null` | `Rfc` |

---

## 4. `static`

Recorrido: [m02-tema-04-static.html](../interactivos/m02-tema-04-static.html)

| | Normal | `static` |
|---|---|---|
| **De quién es** | De cada objeto | De la clase |
| **Cuántos hay** | Uno por cada `new` | Uno solo |
| **Cómo se usa** | `rfc.Valor` | `Rfc.Crear(...)` |
| **Tiene `this`** | Sí | No |

Un método `static` no puede leer los datos de un objeto, porque antes del punto está la clase. No sabe cuál de todos.

**Sirve para** funciones que solo calculan, métodos que crean objetos y valores fijos.

**No sirve para datos que cambian.** En una API, si guardo el emisor en un `static`, Luis le cambia el emisor a Ana. En mi máquina no falla, porque pruebo yo solo.

---

## 5. `sealed` y `partial`

Control: [m02-tema-05-partial.html](../interactivos/m02-tema-05-partial.html)

- **`sealed`:** nadie puede heredar de la clase. No limita dónde se usa.
- **`partial`:** una sola clase escrita en varios archivos. Existe sobre todo por el código generado. Si escribo en el archivo de la herramienta, mi código se pierde cuando lo vuelve a generar.

Si una clase tiene 3,000 líneas, `partial` no la arregla. Hay que separarla en varias clases.

---

## 6. `record` y clases inmutables

Control: [m02-tema-06-record.html](../interactivos/m02-tema-06-record.html)

Un `record` es una clase a la que C# le escribe el código repetitivo:

```csharp
record Concepto(string Descripcion, int Cantidad, decimal Precio);
```

Sigue siendo tipo por referencia. Para cambiar un dato se hace una copia:

```csharp
var corregido = original with { Precio = 450m };    // original no cambia
```

| Pregunta | Uso | Ejemplo |
|---|---|---|
| ¿Importa qué datos trae? | `record` | Un domicilio, un concepto, un RFC |
| ¿Importa cuál es, y cambia con el tiempo? | `class` | Un pedido, un comprobante |

Un billete de 100 por otro de 100 da igual. Dos personas que se llaman igual siguen siendo dos personas.

---

## 7. Igualdad

Recorrido: [m02-tema-07-igualdad.html](../interactivos/m02-tema-07-igualdad.html) | Práctica: [m02-practica-static-igualdad.html](../interactivos/m02-practica-static-igualdad.html)

| | Qué se pregunta | Dos objetos con los mismos datos |
|---|---|:--:|
| `class` | ¿Es el mismo objeto? | `False` |
| `record` | ¿Trae los mismos datos? | `True` |

- **`==`** y **`Equals`** dicen si son iguales.
- **`GetHashCode`** da un número para encontrar rápido el objeto en un `HashSet` o un `Dictionary`.

**Si dos objetos son iguales, su hash code debe ser el mismo.** Si cambio `Equals` y no `GetHashCode`, el dato está en el `HashSet` y no lo encuentra.

En la práctica: si necesito comparar por datos, uso `record`. C# escribe las tres piezas.

---

## Proyecto

| Clase | Tipo | Qué hace |
|---|---|---|
| [Rfc](../proyecto-cfdi/Cfdi.Dominio/Rfc.cs) | `record` | Solo se crea con `Crear`. No puede existir uno inválido |
| [Concepto](../proyecto-cfdi/Cfdi.Dominio/Concepto.cs) | `record` | Un renglón de la factura. Calcula su importe |
| [Emisor](../proyecto-cfdi/Cfdi.Dominio/Emisor.cs) | `record` | Quien hace la factura |
| [Receptor](../proyecto-cfdi/Cfdi.Dominio/Receptor.cs) | `record` | A quien se la hacen |
| [Comprobante](../proyecto-cfdi/Cfdi.Dominio/Comprobante.cs) | `class` | Nace vigente, se cancela, agrega conceptos y calcula totales |

**Decisiones que tomé:**

- `Emisor` y `Receptor` reciben un `Rfc`, no un texto. Si les llega uno, ya es válido.
- El IVA se calcula por concepto y no sobre el subtotal. Se parece más a un CFDI real. Con tres conceptos de 10.03 el total es 34.89. Sobre el subtotal daría 34.90.

**Lo que aprendí:**

- Primero limpiar y después validar. Hay que validar lo mismo que se va a guardar.
- `null < 12` da `false` y no truena. Por eso el `null` se revisa primero.
- .NET compila todos los `.cs` de la carpeta. Si un archivo tiene un error, no corre ninguna prueba.

**Pendiente para el Módulo 3:** `Emisor` y `Receptor` se parecen mucho.

---

## Examen

| Vuelta | Resultado |
|---|---|
| Primera | 5 de 10 |
| Segunda, solo lo que fallé | 4 de 5. Aprobado |

Para repetirlo: [m02-examen.html](../interactivos/m02-examen.html)

### Lo que más me costó

- **La igualdad.** Se me volteaba qué da `True` y qué da `False`. Me ayudó pensar que *record* es un registro, como un renglón de una tabla.
- **Dónde va cada pieza de una clase.** Lo entendí al armarla por partes.
- **Cuándo usar `Crear`.** Pensaba que todas las clases lo llevaban.

### Repaso rápido

<details>
<summary>¿Por qué <code>ObtenerTipo</code> no revisa si el RFC es válido?</summary>

Porque si el objeto existe, `Crear` ya lo validó. El constructor es `private`, así que no hay otra forma de crearlo.

</details>

<details>
<summary>¿Por qué <code>Comprobante</code> es <code>class</code> y no <code>record</code>?</summary>

Porque importa cuál es. Dos comprobantes con los mismos datos son dos facturas. Si cancelo una, la otra sigue vigente.

</details>

<details>
<summary>¿Qué gano con <code>sealed</code>?</summary>

Que nadie puede crear otra clase a partir de esa y cambiarle el comportamiento.

</details>
