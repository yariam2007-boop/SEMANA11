using System;

class Program
{
    static void Main(string[] args)
    {
        // Arreglo para guardar el stock de 4 productos
        int[] stock = new int[4];

        // Registrar stock inicial
        for (int i = 0; i < stock.Length; i++)
        {
            Console.Write($"Stock del producto {i}: ");
            stock[i] = int.Parse(Console.ReadLine());
        }

        // Solicitar índice a modificar
        Console.Write("Índice a modificar: ");
        int indice = int.Parse(Console.ReadLine());

        // Validar índice
        if (indice >= 0 && indice < stock.Length)
        {
            Console.Write("Nuevo stock: ");
            int nuevo = int.Parse(Console.ReadLine());

            // Modificar stock
            stock[indice] = nuevo;
        }
        else
        {
            Console.WriteLine("Índice no válido");
        }

        Console.WriteLine("\nStock actualizado:");

        // Mostrar stock actualizado
        for (int i = 0; i < stock.Length; i++)
        {
            Console.WriteLine($"Índice {i}: {stock[i]}");
        }
    }
}
