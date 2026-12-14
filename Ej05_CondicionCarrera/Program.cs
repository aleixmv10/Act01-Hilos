using System;
using System.Threading;

// Ejercicio 5 - Condiciones de carrera
// Lanza 4 hilos x 100000 incrementos con cada una de las tres versiones.

class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    // Lanza los hilos con la acción indicada y espera a que terminen.
    static void Lanzar(Action incrementar)
    {
        Thread[] t = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    incrementar();
            });
            t[i].Start();
        }
        foreach (Thread h in t)
            h.Join();
    }

    static void Main()
    {
        Contador c = new Contador();
        Lanzar(c.Incrementar);
        Console.WriteLine($"Sin proteger  -> Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");

        ContadorLock cl = new ContadorLock();
        Lanzar(cl.Incrementar);
        Console.WriteLine($"Con lock      -> Esperado: {HILOS * VUELTAS} Obtenido: {cl.Valor}");

        ContadorInterlocked ci = new ContadorInterlocked();
        Lanzar(ci.Incrementar);
        Console.WriteLine($"Interlocked   -> Esperado: {HILOS * VUELTAS} Obtenido: {ci.Valor}");
    }
}
