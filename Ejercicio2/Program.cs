using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Cantidad de estudiantes: ");
        int n = int.Parse(Console.ReadLine());

        // Crear arreglo de notas
        double[] notas = new double[n];

        // Acumulador para la suma
        double suma = 0;

        // Registrar notas y sumar
        for (int i = 0; i < notas.Length; i++)
        {
            Console.Write($"Nota {i + 1}: ");
            notas[i] = double.Parse(Console.ReadLine());

            suma = suma + notas[i];
        }

        // Tomar la primera nota como referencia
        double minima = notas[0];
        double maxima = notas[0];

        // Buscar mínima y máxima
        for (int i = 1; i < notas.Length; i++)
        {
            if (notas[i] < minima)
            {
                minima = notas[i];
            }

            if (notas[i] > maxima)
            {
                maxima = notas[i];
            }
        }

        // Calcular promedio
        double promedio = suma / n;

        Console.WriteLine();
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Nota mínima: {minima:F2}");
        Console.WriteLine($"Nota máxima: {maxima:F2}");
    }
}
