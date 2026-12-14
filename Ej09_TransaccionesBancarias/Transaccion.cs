// Datos de una transferencia: cuenta de origen, cuenta de destino y cantidad.
class Transaccion
{
    public int Origen { get; }
    public int Destino { get; }
    public int Cantidad { get; }

    // Valor especial que indica "no hay más transferencias".
    // El lector mete una por cada trabajador al final del buffer.
    public bool EsFin { get; }

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
        EsFin = false;
    }

    private Transaccion()
    {
        EsFin = true;
    }

    public static Transaccion CrearFin()
    {
        return new Transaccion();
    }

    public override string ToString()
    {
        return EsFin ? "FIN" : $"{Cantidad} € de cuenta {Origen} a cuenta {Destino}";
    }
}
