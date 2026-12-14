using System;
using System.Threading;

// Ejercicio 6 - Cuenta bancaria
// Parte A: 500000 ingresos y 500000 retiradas de 10 € a la vez, con lock.
// Parte B: un hilo retira 50 con saldo 0 y espera a que otro ingrese 5 x 10.

class Ej6
{
    static void ParteA()
    {
        Cuenta c = new Cuenta(10000);
        Thread ing = new Thread(() => { for (int i = 0; i < 500000; i++) c.Ingresar(10); });
        Thread ret = new Thread(() => { for (int i = 0; i < 500000; i++) c.Retirar(10); });
        ing.Start();
        ret.Start();
        ing.Join();
        ret.Join();
        Console.WriteLine($"Parte A -> Saldo final: {c.Saldo} (esperado 10000)");
    }

    static void ParteB()
    {
        CuentaConEspera c = new CuentaConEspera(0);

        Thread retirador = new Thread(() => c.Retirar(50));
        retirador.Name = "Retirador";

        Thread ingresador = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });
        ingresador.Name = "Ingresador";

        retirador.Start();
        ingresador.Start();
        retirador.Join();
        ingresador.Join();

        Console.WriteLine($"Parte B -> Saldo final: {c.Saldo} (esperado 0)");
    }

    static void Main()
    {
        ParteA();
        Console.WriteLine();
        ParteB();
    }
}
