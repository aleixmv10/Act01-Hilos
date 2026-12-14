// Sumador del ejercicio 3 (necesario para el caso B).
class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;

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
