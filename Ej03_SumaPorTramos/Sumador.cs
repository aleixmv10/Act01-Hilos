// Ejercicio 3 - Clase Sumador completada.
// Cada objeto suma su propio tramo [ini, fin) del array y guarda el
// resultado en su propia propiedad: no comparte nada que se escriba.

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin; // tramo [ini, fin)

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
            suma += datos[i];
        Resultado = suma;
    }
}
