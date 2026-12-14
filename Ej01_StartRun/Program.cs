using System;
using System.Threading;

// Ejercicio 1 - Start() y Run()
// Versión final: Ana y Beto trabajan a la vez en dos hilos distintos
// y "Fin de Main" sale siempre el último gracias a Join().

class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        // Se crea un hilo por objeto. Se le pasa el método Run (sin paréntesis):
        // no se ejecuta aquí, se ejecutará cuando el hilo arranque.
        Thread hiloA = new Thread(a.Run);
        Thread hiloB = new Thread(b.Run);

        // Start() pide al sistema que lance el hilo y vuelve enseguida.
        hiloA.Start();
        hiloB.Start();

        // Join() bloquea a Main hasta que el hilo termina.
        hiloA.Join();
        hiloB.Join();

        Console.WriteLine("Fin de Main");
    }
}
