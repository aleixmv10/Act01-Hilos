using System.Threading;

// Ejercicio 7 - Cola circular monitorizada (huecos completados).
class Cola
{
    private readonly int[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public Cola(int tam)
    {
        datos = new int[tam];
    }

    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)       // cola llena: el productor espera
                Monitor.Wait(cerrojo);
            datos[sigEnt] = x;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo);             // (1) avisa a los consumidores de que hay un dato
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)                  // (2) cola vacía: el consumidor espera
                Monitor.Wait(cerrojo);
            int x = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length;  // (3) avanza una posición, volviendo a 0 al final
            ocupados--;                            // (4) hay un elemento menos
            Monitor.PulseAll(cerrojo);             // avisa al productor de que hay un hueco libre
            return x;
        }
    }
}
