using System.Threading;

// Caso D corregido: PulseAll solo se puede llamar teniendo el cerrojo.
class AvisoD
{
    private readonly object cerrojo = new object();
    private bool listo;

    public void Avisar()
    {
        lock (cerrojo)                 // CORREGIDO: antes no había lock
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
                Monitor.Wait(cerrojo);
        }
    }
}
