using System;
using System.Threading;

// Ejercicio 4 - Estados de un hilo
// Programa del enunciado con la línea extra de la pregunta 3
// (IsAlive antes de Start).

class Ej4
{
    static void Main()
    {
        Thread t = new Thread(() => Thread.Sleep(500));

        Console.WriteLine($"(0) IsAlive antes de Start: {t.IsAlive}"); // pregunta 3
        Console.WriteLine($"(1) antes de Start(): {t.ThreadState}");
        t.Start();
        Console.WriteLine($"(2) justo después de Start(): {t.ThreadState}");
        Thread.Sleep(100);
        Console.WriteLine($"(3) tras Sleep(100) en Main: {t.ThreadState}");
        t.Join();
        Console.WriteLine($"(4) tras Join(): {t.ThreadState}");
        Console.WriteLine($"(5) IsAlive: {t.IsAlive}");
    }
}
