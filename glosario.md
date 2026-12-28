# Glosario

Sale de lo que contesté en las clases, corregido donde hacía falta. Lo voy cambiando con mis palabras conforme avanzo.

## Módulo 1

| Concepto | Qué es |
|---|---|
| Tipo por valor | La variable guarda el dato. Al copiarla tengo dos datos separados |
| Tipo por referencia | La variable guarda una dirección. Al copiarla tengo dos variables hacia el mismo objeto |
| Pasar por referencia | El método trabaja con mi variable propia, no con una copia. Se usa `ref`, `out` o `in` |
| Stack | Donde viven las variables locales. Se limpia al terminar el método |
| Heap | Donde viven los objetos, los arreglos y los strings |
| Garbage collector | Limpia del heap lo que ya nadie apunta. Él decide cuándo |
| Boxing | Meter un tipo por valor en un `object`. Se crea una caja con una copia |
| Unboxing | Sacar el dato de la caja, con su tipo exacto |
| Copia superficial | Otra lista con los mismos objetos adentro |
| Copia profunda | Otra lista con otros objetos adentro |
| Inmutable | No cambia después de crearse. Para cambiarlo se crea otro |
| Nullable | Un tipo que puede no tener valor. `null` no es lo mismo que cero |
| `enum` | Una lista de opciones con nombre. Por dentro es un número |
| Tupla | Varios datos juntos sin crear una clase |

## Módulo 2

| Concepto | Qué es |
|---|---|
| Clase | La definición. Como el formato en blanco de una factura |
| Objeto | Una factura ya llena. Se crea con `new` |
| Estado | Los datos que trae un objeto en este momento |
| `this` | El objeto que está antes del punto |
| Encapsulamiento | Que un objeto cuide su propio estado |
| Constructor | El código que corre al hacer `new`. Hace que el objeto nazca válido, o no nazca |
| Propiedad | La puerta para leer o cambiar un dato |
| `static` | El dato o método es de la clase. Hay uno solo para todos |
| `sealed` | Nadie puede heredar de la clase |
| `partial` | Una clase escrita en varios archivos |
| `record` | Una clase que se compara por sus datos |
| `with` | Hace una copia de un `record` con un dato cambiado |
| Hash code | Un número para encontrar rápido un objeto en un `HashSet` o `Dictionary` |
| Modelo anémico | Una clase con puros datos y sin reglas |
