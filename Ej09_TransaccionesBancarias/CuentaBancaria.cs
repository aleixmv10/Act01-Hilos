// Guarda el saldo de una cuenta.
// No lleva lock propio: el Banco la protege con un único cerrojo para que
// la transferencia completa (reintegro + ingreso) sea indivisible.
class CuentaBancaria
{
    public int Numero { get; }
    public int Saldo { get; private set; }

    public CuentaBancaria(int numero, int saldoInicial)
    {
        Numero = numero;
        Saldo = saldoInicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant;
    }
}
