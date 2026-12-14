using System;
using System.Threading;

// Ejercicio 3 - Suma por tramos
// Suma 1..1000 repartiendo el trabajo entre HILOS hilos.
// Para cambiar a 8 hilos solo hay que cambiar la constante HILOS.

class Ej3
{
    const int N = 1000;
    const int HILOS = 4;

    static void Main()
    {
        int[] datos = new int[N];
        for (int i = 0; i < N; i++)
            datos[i] = i + 1;          // 1, 2, ..., 1000

        Sumador[] sumadores = new Sumador[HILOS];
        Thread[] hilos = new Thread[HILOS];
        int tam = N / HILOS;           // 250 con 4 hilos, 125 con 8

        for (int k = 0; k < HILOS; k++)
        {
            int ini = k * tam;
            // El último tramo llega hasta el final por si N no es divisible entre HILOS.
            int fin = (k == HILOS - 1) ? N : ini + tam;
            sumadores[k] = new Sumador(datos, ini, fin);
            hilos[k] = new Thread(sumadores[k].Run);
        }

        foreach (Thread h in hilos)
            h.Start();

        foreach (Thread h in hilos)
            h.Join();

        long total = 0;
        for (int k = 0; k < HILOS; k++)
        {
            Console.WriteLine($"Hilo {k}: {sumadores[k].Resultado}");
            total += sumadores[k].Resultado;
        }

        Console.WriteLine($"Total: {total} (esperado 500500)");
    }
}
