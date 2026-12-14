using System;
using System.Threading;

// Clase Hilo de apoyo para el caso A: escribe su nombre varias veces con pausas.
class Hilo
{
    private readonly string nombre;

    public Hilo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"  {nombre} {i}");
            Thread.Sleep(50);
        }
    }
}
