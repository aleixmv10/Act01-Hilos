using System;
using System.Threading;

// Ejercicio 8 - Caza de errores
// Cada método ejecuta la versión CORREGIDA de un caso.

class Ej8
{
    static void CasoA()
    {
        Console.WriteLine("A) Hilos que trabajan a la vez");
        Hilo uno = new Hilo("Jamaica");
        Hilo dos = new Hilo("Fiji");
        Thread t1 = new Thread(uno.Run);   // antes: uno.Run();
        Thread t2 = new Thread(dos.Run);   // antes: dos.Run();
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("  Los dos hilos han trabajado a la vez");
    }

    static void CasoB()
    {
        Console.WriteLine("B) Esperar al hilo antes de leer el resultado");
        int[] datos = new int[5000000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = 1;
        Sumador s = new Sumador(datos, 0, datos.Length);
        Thread t = new Thread(s.Run);
        t.Start();
        t.Join();                          // CORREGIDO: faltaba esperar
        Console.WriteLine($"  Suma: {s.Resultado} (esperado 5000000)");
    }

    static void CasoC()
    {
        Console.WriteLine("C) Varios hilos retirando: el saldo nunca es negativo");
        CuentaC c = new CuentaC();
        Thread[] retiradores = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            retiradores[i] = new Thread(() => c.Retirar(30));
            retiradores[i].Start();
        }
        Thread ingresador = new Thread(() =>
        {
            for (int i = 0; i < 9; i++)
            {
                Thread.Sleep(20);
                c.Ingresar(10);
            }
        });
        ingresador.Start();
        foreach (Thread t in retiradores) t.Join();
        ingresador.Join();
        Console.WriteLine($"  Saldo final: {c.Saldo} (esperado 0)");
    }

    static void CasoD()
    {
        Console.WriteLine("D) Avisar con el cerrojo tomado");
        AvisoD a = new AvisoD();
        Thread esperador = new Thread(() =>
        {
            a.Esperar();
            Console.WriteLine("  El hilo que esperaba ha recibido el aviso");
        });
        esperador.Start();
        Thread.Sleep(100);
        a.Avisar();                        // ya no lanza SynchronizationLockException
        esperador.Join();
    }

    static void CasoE()
    {
        Console.WriteLine("E) Un único cerrojo compartido");
        ContadorE c = new ContadorE();
        Thread[] t = new Thread[4];
        for (int i = 0; i < 4; i++)
        {
            t[i] = new Thread(() => { for (int j = 0; j < 100000; j++) c.Incrementar(); });
            t[i].Start();
        }
        foreach (Thread h in t) h.Join();
        Console.WriteLine($"  Esperado: 400000 Obtenido: {c.Valor}");
    }

    static void Main()
    {
        CasoA(); Console.WriteLine();
        CasoB(); Console.WriteLine();
        CasoC(); Console.WriteLine();
        CasoD(); Console.WriteLine();
        CasoE();
    }
}
