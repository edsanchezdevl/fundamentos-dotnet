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
