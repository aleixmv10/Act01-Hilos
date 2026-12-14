# Act01 · Funcionamiento de los hilos (C#)

Cada ejercicio es un **proyecto de consola independiente** (.NET 8) dentro de la solución `Act01-Hilos.sln`.

| Carpeta | Ejercicio | Tema |
|---|---|---|
| `Ej01_StartRun` | 1 · Start() o Run() | Crear y lanzar hilos |
| `Ej02_ParesImpares` | 2 · Pares e impares | Hilos con un método común |
| `Ej03_SumaPorTramos` | 3 · Suma por tramos | Join y reparto de trabajo |
| `Ej04_EstadosHilo` | 4 · Estados de un hilo | Ciclo de vida |
| `Ej05_CondicionCarrera` | 5 · Condición de carrera | lock e Interlocked |
| `Ej06_CuentaBancaria` | 6 · Cuenta bancaria | lock y Wait/PulseAll |
| `Ej07_ProductorConsumidor` | 7 · Productor y consumidor | Cola monitorizada |
| `Ej08_CazaErrores` | 8 · Caza de errores | Fallos típicos (versiones corregidas) |
| `Ej09_TransaccionesBancarias` | 9 · Proyecto final | Transacciones bancarias (un archivo por clase) |

## Cómo ejecutar

Desde Visual Studio: abre `Act01-Hilos.sln`, clic derecho en el proyecto → *Establecer como proyecto de inicio* → F5.

Desde la terminal:

```bash
dotnet run --project Ej01_StartRun
dotnet run --project Ej09_TransaccionesBancarias
# Ejercicio 9 leyendo las transferencias de un archivo (pregunta 3 opcional):
cd Ej09_TransaccionesBancarias && dotnet run -- transferencias.txt
```

Con hilos, la salida puede cambiar de una ejecución a otra: es lo esperado.
