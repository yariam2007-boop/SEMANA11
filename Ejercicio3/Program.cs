using System;

class Program
{
    static void Main(string[] args)
    {
        // Arreglo para guardar 5 códigos de productos
        int[] codigos = new int[5];

        // Registrar códigos
        for (int i = 0; i < codigos.Length; i++)
        {
            Console.Write($"Código {i + 1}: ");
            codigos[i] = int.Parse(Console.ReadLine());
        }

        // Código a buscar
        Console.Write("Código a buscar: ");
        int buscado = int.Parse(Console.ReadLine());

        // Variable para guardar la posición encontrada
        int posicion = -1;

        // Buscar código
        for (int i = 0; i < codigos.Length; i++)
        {
            if (codigos[i] == buscado)
            {
                posicion = i;
            }
        }

        // Mostrar resultado
        if (posicion != -1)
        {
            Console.WriteLine($"Código encontrado en índice {posicion}");
        }
        else
        {
            Console.WriteLine("Código no encontrado");
        }
    }
}
