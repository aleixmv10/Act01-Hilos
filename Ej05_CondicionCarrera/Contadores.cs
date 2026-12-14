using System.Threading;

// Ejercicio 5 - Las tres versiones del contador.

// Versión original (SIN proteger): pierde incrementos.
class Contador
{
    public int Valor;

    public void Incrementar()
    {
        Valor++;   // leer, sumar 1, escribir: tres pasos que se pueden mezclar
    }
}

// Versión corregida 1: lock sobre un objeto privado.
class ContadorLock
{
    private readonly object cerrojo = new object();
    private int valor;

    public int Valor
    {
        get { lock (cerrojo) { return valor; } }
    }

    public void Incrementar()
    {
        lock (cerrojo)
        {
            valor++;   // solo un hilo a la vez puede estar aquí dentro
        }
    }
}

// Versión corregida 2: Interlocked.Increment.
// Valor tiene que ser un CAMPO porque Interlocked necesita "ref Valor"
// (la dirección de memoria) y una propiedad no se puede pasar por ref.
class ContadorInterlocked
{
    public int Valor;

    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);   // leer+sumar+escribir en una sola operación atómica
    }
}
