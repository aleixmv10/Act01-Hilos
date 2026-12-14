using System;
using System.IO;

// Hilo lector: genera las transferencias (o las lee de un archivo) y las
// deja en el buffer. Al acabar mete un FIN por cada trabajador.
class Lector
{
    public const int NUM_TRANSFERENCIAS = 200;

    private readonly BufferTransacciones buffer;
    private readonly int numTrabajadores;
    private readonly string rutaArchivo;   // null = generar aleatorias

    public int Generadas { get; private set; }

    public Lector(BufferTransacciones buffer, int numTrabajadores, string rutaArchivo = null)
    {
        this.buffer = buffer;
        this.numTrabajadores = numTrabajadores;
        this.rutaArchivo = rutaArchivo;
    }

    public void Run()
    {
        if (rutaArchivo == null)
            GenerarAleatorias();
        else
            LeerDeArchivo();

        // Un valor de fin por trabajador: cada uno consume exactamente uno y termina.
        for (int i = 0; i < numTrabajadores; i++)
            buffer.Almacenar(Transaccion.CrearFin());
    }

    private void GenerarAleatorias()
    {
        Random rnd = new Random();
        for (int i = 0; i < NUM_TRANSFERENCIAS; i++)
        {
            int origen = rnd.Next(Banco.NUM_CUENTAS);
            int destino;
            do
            {
                destino = rnd.Next(Banco.NUM_CUENTAS);
            } while (destino == origen);           // origen distinto del destino
            int cantidad = rnd.Next(1, 601);        // entre 1 y 600

            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            Generadas++;
        }
    }

    // Pregunta 3 (opcional): cada línea del archivo es "origen;destino;cantidad".
    private void LeerDeArchivo()
    {
        foreach (string linea in File.ReadLines(rutaArchivo))
        {
            if (string.IsNullOrWhiteSpace(linea) || linea.StartsWith("#"))
                continue;
            string[] partes = linea.Split(';');
            int origen = int.Parse(partes[0]);
            int destino = int.Parse(partes[1]);
            int cantidad = int.Parse(partes[2]);
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            Generadas++;
        }
    }
}
