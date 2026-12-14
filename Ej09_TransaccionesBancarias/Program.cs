using System;
using System.Threading;

// Ejercicio 9 - Proyecto: transacciones bancarias
// Uso:  dotnet run                      -> 200 transferencias aleatorias
//       dotnet run -- transferencias.txt -> transferencias leídas de archivo

class Program
{
    const int NUM_TRABAJADORES = 3;
    const int TAM_BUFFER = 10;

    static void Main(string[] args)
    {
        string ruta = args.Length > 0 ? args[0] : null;

        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(TAM_BUFFER);

        Lector lector = new Lector(buffer, NUM_TRABAJADORES, ruta);
        Thread hiloLector = new Thread(lector.Run) { Name = "Lector" };

        Trabajador[] trabajadores = new Trabajador[NUM_TRABAJADORES];
        Thread[] hilosTrabajadores = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            trabajadores[i] = new Trabajador(buffer, banco);
            hilosTrabajadores[i] = new Thread(trabajadores[i].Run) { Name = $"Trabajador {i}" };
        }

        hiloLector.Start();
        foreach (Thread t in hilosTrabajadores)
            t.Start();

        hiloLector.Join();
        foreach (Thread t in hilosTrabajadores)
            t.Join();

        Console.WriteLine(ruta == null
            ? $"Transferencias generadas: {lector.Generadas}"
            : $"Transferencias leídas de {ruta}: {lector.Generadas}");
        for (int i = 0; i < NUM_TRABAJADORES; i++)
            Console.WriteLine($"  Trabajador {i} ha procesado {trabajadores[i].Procesadas}");

        Console.WriteLine("Saldos finales:");
        banco.MostrarSaldos();

        int total = banco.SaldoTotal;
        int suma = banco.Aplicadas + banco.Rechazadas;
        Console.WriteLine($"Suma de saldos: {total} (debe ser {Banco.NUM_CUENTAS * Banco.SALDO_INICIAL}) -> {(total == Banco.NUM_CUENTAS * Banco.SALDO_INICIAL ? "OK" : "ERROR")}");
        Console.WriteLine($"Aplicadas: {banco.Aplicadas} + Rechazadas: {banco.Rechazadas} = {suma} (debe ser {lector.Generadas}) -> {(suma == lector.Generadas ? "OK" : "ERROR")}");
    }
}
