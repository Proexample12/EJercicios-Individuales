using System;

namespace BusquedaLinealArreglo
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Búsqueda Lineal en un Arreglo");


            var rnd = new Random();
            int[] arreglo = new int[20];
            for (int i = 0; i < arreglo.Length; i++)
            {
                arreglo[i] = rnd.Next(0, 100);
            }

            Console.WriteLine("Arreglo generado:");
            Console.WriteLine(string.Join(", ", arreglo));

            
            Console.WriteLine();
            Console.Write("Ingrese el número a buscar: ");
            int numeroBuscado;
            while (!int.TryParse(Console.ReadLine(), out numeroBuscado))
            {
                Console.Write("Entrada inválida. Ingrese un número entero: ");
            }

            // Búsqueda lineal
            int indice = BusquedaLineal(arreglo, numeroBuscado);

            // Mostrar resultado
            if (indice != -1)
            {
                Console.WriteLine($"Número encontrado en el índice {indice} (posición {indice + 1}).");
            }
            else
            {
                Console.WriteLine("Número no encontrado en el arreglo.");
            }

            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }

        // Devuelve el índice de la primera aparición o -1 si no existe
        static int BusquedaLineal(int[] arreglo, int valor)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (arreglo[i] == valor)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
