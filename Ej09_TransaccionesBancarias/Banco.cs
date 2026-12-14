using System;

// Tiene 5 cuentas con 1000 € cada una y aplica las transferencias.
class Banco
{
    public const int NUM_CUENTAS = 5;
    public const int SALDO_INICIAL = 1000;

    private readonly CuentaBancaria[] cuentas = new CuentaBancaria[NUM_CUENTAS];
    private readonly object cerrojo = new object();
    private int aplicadas, rechazadas;

    public Banco()
    {
        for (int i = 0; i < NUM_CUENTAS; i++)
            cuentas[i] = new CuentaBancaria(i, SALDO_INICIAL);
    }

    // Toda la transferencia se hace dentro de UN SOLO lock: comprobar saldo,
    // sacar del origen y meter en el destino ocurre sin que otro hilo pueda
    // ver un estado intermedio. Al haber un único cerrojo no puede haber
    // interbloqueo entre transferencias cruzadas.
    public bool Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            CuentaBancaria origen = cuentas[t.Origen];
            CuentaBancaria destino = cuentas[t.Destino];

            if (origen.Saldo < t.Cantidad)
            {
                rechazadas++;
                return false;
            }

            origen.Reintegro(t.Cantidad);
            destino.Ingreso(t.Cantidad);
            aplicadas++;
            return true;
        }
    }

    public int Aplicadas { get { lock (cerrojo) { return aplicadas; } } }
    public int Rechazadas { get { lock (cerrojo) { return rechazadas; } } }

    public int SaldoTotal
    {
        get
        {
            lock (cerrojo)
            {
                int total = 0;
                foreach (CuentaBancaria c in cuentas)
                    total += c.Saldo;
                return total;
            }
        }
    }

    public void MostrarSaldos()
    {
        lock (cerrojo)
        {
            foreach (CuentaBancaria c in cuentas)
                Console.WriteLine($"  Cuenta {c.Numero}: {c.Saldo,5} €");
        }
    }
}
