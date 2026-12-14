// Caso E corregido: todos los hilos comparten el MISMO objeto cerrojo.
class ContadorE
{
    private readonly object cerrojo = new object();   // CORREGIDO: un único cerrojo, creado una vez
    public int Valor;

    public void Incrementar()
    {
        lock (cerrojo)                                // antes: lock (new object())
        {
            Valor++;
        }
    }
}
