using System.Threading;

// Caso C corregido: la espera va dentro de un while.
class CuentaC
{
    private int saldo;
    private readonly object cerrojo = new object();

    public int Saldo { get { lock (cerrojo) { return saldo; } } }

    public void Ingresar(int c)
    {
        lock (cerrojo)
        {
            saldo += c;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int c)
    {
        lock (cerrojo)
        {
            while (saldo < c)          // CORREGIDO: antes era "if"
                Monitor.Wait(cerrojo);
            saldo -= c;
        }
    }
}
