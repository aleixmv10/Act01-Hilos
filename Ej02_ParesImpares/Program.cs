using System;
using System.Threading;

// Ejercicio 2 - Pares e impares
// Dos hilos con nombre usan el MISMO método: lo único que cambia
// es el número por el que empiezan.

class Ej2
{
    const int LIMITE = 10;

    // Método común a los dos hilos. Empieza en 'inicio' y avanza de 2 en 2.
    static void Escribir(int inicio)
    {
        for (int n = inicio; n <= LIMITE; n += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {n}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread pares = new Thread(() => Escribir(0));
        Thread impares = new Thread(() => Escribir(1));

        pares.Name = "pares";
        impares.Name = "impares";

        pares.Start();
        impares.Start();

        pares.Join();
        impares.Join();

        Console.WriteLine("Fin");
    }
}
