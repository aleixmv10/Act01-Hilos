using System;
using System.Threading;

// Ejercicio 6 - Parte A: cuenta segura con lock.
class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo -= cantidad;
        }
    }
}

// Ejercicio 6 - Parte B: Retirar espera si no hay saldo suficiente.
class CuentaConEspera
{
    private int saldo;
    private readonly object cerrojo = new object();

    public CuentaConEspera(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Ingresa {cantidad}. Saldo: {saldo}");
            // Despierta a todos los que esperan: alguno quizá ya puede retirar.
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            // while y no if: al despertar hay que volver a comprobar la condición.
            while (saldo < cantidad)
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Quiere retirar {cantidad} pero el saldo es {saldo}. Espera...");
                Monitor.Wait(cerrojo);   // suelta el cerrojo y se duerme hasta un Pulse
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Despierta. Saldo: {saldo}");
            }
            saldo -= cantidad;
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Retira {cantidad}. Saldo: {saldo}");
        }
    }
}
