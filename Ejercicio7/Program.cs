using System;

class Program
{
    static void Main(string[] args)
    {
        int[] asistencia = new int[5];
        bool existeCero = false;
        int indiceModificar, nuevoValor;

        // Registrar asistencias
        for (int i = 0; i < asistencia.Length; i++)
        {
            Console.Write($"Asistencia de la sesión {i + 1}: ");
            asistencia[i] = int.Parse(Console.ReadLine());
        }

        // Mostrar asistencias registradas
        Console.WriteLine("\nAsistencias registradas:");
        for (int i = 0; i < asistencia.Length; i++)
        {
            Console.WriteLine($"Índice {i}: {asistencia[i]}");
        }

        // Verificar si existe alguna sesión con 0 asistentes
        for (int i = 0; i < asistencia.Length; i++)
        {
            if (asistencia[i] == 0)
            {
                existeCero = true;
            }
        }

        if (existeCero)
        {
            Console.WriteLine("\nAlerta: existe una sesión con 0 asistentes");
        }
        else
        {
            Console.WriteLine("\nNo hay sesión con 0 asistentes");
        }

        // Modificar asistencia
        Console.Write("\nIngrese el índice a modificar: ");
        indiceModificar = int.Parse(Console.ReadLine());

        if (indiceModificar >= 0 && indiceModificar < asistencia.Length)
        {
            Console.Write("Ingrese el nuevo valor: ");
            nuevoValor = int.Parse(Console.ReadLine());

            asistencia[indiceModificar] = nuevoValor;
        }
        else
        {
            Console.WriteLine("Índice no válido");
        }

        // Mostrar asistencias actualizadas
        Console.WriteLine("\nAsistencias actualizadas:");
        for (int i = 0; i < asistencia.Length; i++)
        {
            Console.WriteLine($"Índice {i}: {asistencia[i]}");
        }
    }
}
